using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories.Interfaces;
using BancoAula.Api.Services.Interfaces;

namespace BancoAula.Api.Services;

public class CartaoService : ICartaoService
{
    public const decimal LimiteMinimo = 500m;
    public const decimal LimiteMaximo = 20_000m;

    private readonly ICartaoRepository _cartaoRepository;
    private readonly IContaRepository _contaRepository;

    public CartaoService(ICartaoRepository cartaoRepository, IContaRepository contaRepository)
    {
        _cartaoRepository = cartaoRepository;
        _contaRepository = contaRepository;
    }

    public async Task<CartaoResponse> ObterPorIdAsync(int id)
    {
        var cartao = await BuscarCartaoAsync(id);
        return CartaoResponse.De(cartao);
    }

    public async Task<CartaoResponse> EmitirAsync(EmitirCartaoRequest request)
    {
        if (request.Limite < LimiteMinimo || request.Limite > LimiteMaximo)
            throw new ValidacaoException($"O limite deve estar entre R$ {LimiteMinimo:N2} e R$ {LimiteMaximo:N2}.");

        if (decimal.Round(request.Limite, 2) != request.Limite)
            throw new ValidacaoException("O limite deve ter no máximo 2 casas decimais.");

        var conta = await _contaRepository.ObterPorIdAsync(request.ContaId)
            ?? throw new NaoEncontradoException($"Conta {request.ContaId} não encontrada.");

        if (conta.Tipo != TipoConta.Corrente)
            throw new RegraNegocioException("Cartão de crédito só pode ser emitido para conta corrente.");

        if (!conta.Ativa)
            throw new RegraNegocioException("A conta informada está inativa.");

        if (await _cartaoRepository.ContaPossuiCartaoAtivoAsync(conta.Id))
            throw new RegraNegocioException("Essa conta já possui um cartão ativo.");

        var cartao = new Cartao
        {
            ContaId = conta.Id,
            Numero = await GerarNumeroUnicoAsync(),
            NomeImpresso = request.NomeImpresso.Trim().ToUpperInvariant(),
            Limite = request.Limite,
            LimiteDisponivel = request.Limite,
            Status = StatusCartao.Ativo,
            DataEmissao = DateTime.Now
        };

        _cartaoRepository.Adicionar(cartao);
        await _cartaoRepository.SalvarAsync();

        return CartaoResponse.De(cartao);
    }

    public async Task<RegistroCompraResponse> RegistrarCompraAsync(int cartaoId, CompraRequest request)
    {
        ValidacaoValor.ValidarValorMonetario(request.Valor);
        var cartao = await BuscarCartaoAsync(cartaoId);

        if (cartao.Status != StatusCartao.Ativo)
            throw new RegraNegocioException("O cartão está bloqueado e não pode registrar compras.");

        if (request.Valor > cartao.LimiteDisponivel)
            throw new RegraNegocioException(
                $"Limite insuficiente. Limite disponível: R$ {cartao.LimiteDisponivel:N2}.");

        var compra = new CompraCartao
        {
            CartaoId = cartao.Id,
            Descricao = request.Descricao.Trim(),
            Valor = request.Valor,
            DataCompra = DateTime.Now,
            Paga = false
        };

        cartao.LimiteDisponivel -= request.Valor;
        _cartaoRepository.AdicionarCompra(compra);
        await _cartaoRepository.SalvarAsync();

        return new RegistroCompraResponse
        {
            Compra = CompraResponse.De(compra),
            LimiteDisponivel = cartao.LimiteDisponivel
        };
    }

    public async Task<FaturaResponse> ObterFaturaAsync(int cartaoId, int mes, int ano)
    {
        ValidarMesAno(mes, ano);
        var cartao = await BuscarCartaoAsync(cartaoId);

        var compras = await _cartaoRepository.ListarComprasDoMesAsync(cartao.Id, mes, ano);
        var total = compras.Sum(c => c.Valor);
        var totalPago = compras.Where(c => c.Paga).Sum(c => c.Valor);

        return new FaturaResponse
        {
            CartaoId = cartao.Id,
            Mes = mes,
            Ano = ano,
            Total = total,
            TotalPago = totalPago,
            TotalEmAberto = total - totalPago,
            Compras = compras.Select(CompraResponse.De).ToList()
        };
    }

    public async Task<PagamentoFaturaResponse> PagarFaturaAsync(int cartaoId, PagarFaturaRequest request)
    {
        ValidarMesAno(request.Mes, request.Ano);

        var cartao = await _cartaoRepository.ObterComContaAsync(cartaoId)
            ?? throw new NaoEncontradoException($"Cartão {cartaoId} não encontrado.");

        var comprasEmAberto = (await _cartaoRepository.ListarComprasDoMesAsync(cartao.Id, request.Mes, request.Ano))
            .Where(c => !c.Paga)
            .ToList();

        var total = comprasEmAberto.Sum(c => c.Valor);
        if (total == 0)
            throw new RegraNegocioException("Essa fatura não tem valor em aberto.");

        var conta = cartao.Conta;
        if (!conta.Ativa)
            throw new RegraNegocioException("A conta vinculada ao cartão está inativa.");

        if (conta.Saldo < total)
            throw new SaldoInsuficienteException();

        conta.Debitar(total, TipoTransacao.PagamentoFatura,
            $"Pagamento da fatura {request.Mes:00}/{request.Ano} do cartão final {cartao.Numero[^4..]}");

        foreach (var compra in comprasEmAberto)
            compra.Paga = true;

        // o valor pago volta para o limite disponível
        cartao.LimiteDisponivel += total;

        // débito, transação, compras e limite gravados num único SaveChanges (atômico)
        await _cartaoRepository.SalvarAsync();

        return new PagamentoFaturaResponse
        {
            CartaoId = cartao.Id,
            Mes = request.Mes,
            Ano = request.Ano,
            ValorPago = total,
            ComprasPagas = comprasEmAberto.Count,
            LimiteDisponivel = cartao.LimiteDisponivel,
            SaldoConta = conta.Saldo
        };
    }

    public async Task<CartaoResponse> BloquearAsync(int cartaoId)
    {
        var cartao = await BuscarCartaoAsync(cartaoId);

        if (cartao.Status == StatusCartao.Bloqueado)
            throw new RegraNegocioException("O cartão já está bloqueado.");

        cartao.Status = StatusCartao.Bloqueado;
        await _cartaoRepository.SalvarAsync();

        return CartaoResponse.De(cartao);
    }

    public async Task<CartaoResponse> DesbloquearAsync(int cartaoId)
    {
        var cartao = await _cartaoRepository.ObterComContaAsync(cartaoId)
            ?? throw new NaoEncontradoException($"Cartão {cartaoId} não encontrado.");

        if (cartao.Status == StatusCartao.Ativo)
            throw new RegraNegocioException("O cartão já está ativo.");

        if (!cartao.Conta.Ativa)
            throw new RegraNegocioException("A conta do cartão está encerrada.");

        // enquanto este estava bloqueado, a conta pode ter recebido um cartão novo
        if (await _cartaoRepository.ContaPossuiCartaoAtivoAsync(cartao.ContaId))
            throw new RegraNegocioException("A conta já possui outro cartão ativo.");

        cartao.Status = StatusCartao.Ativo;
        await _cartaoRepository.SalvarAsync();

        return CartaoResponse.De(cartao);
    }

    private static void ValidarMesAno(int mes, int ano)
    {
        if (mes < 1 || mes > 12)
            throw new ValidacaoException("Informe um mês entre 1 e 12.");

        if (ano < 2000 || ano > 2100)
            throw new ValidacaoException("Informe um ano válido.");
    }

    private async Task<string> GerarNumeroUnicoAsync()
    {
        string numero;
        do
        {
            // número fictício de 16 dígitos; repete caso já exista outro cartão com ele
            numero = "5" + string.Concat(Enumerable.Range(0, 15).Select(_ => Random.Shared.Next(0, 10)));
        }
        while (await _cartaoRepository.NumeroExisteAsync(numero));

        return numero;
    }

    private async Task<Cartao> BuscarCartaoAsync(int id)
    {
        return await _cartaoRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Cartão {id} não encontrado.");
    }
}
