using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Models;
using ProyectoEcoCycle.Shared.Domain;

public class RecompensaDataService : IRecompensaDataService
{
    private readonly IRecompensaRepository _recompensaRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUsuarioRecompensaRepository _usuarioRecompensaRepository;

    public RecompensaDataService(
        IRecompensaRepository recompensaRepository,
        IUsuarioRepository usuarioRepository,
        IUsuarioRecompensaRepository usuarioRecompensaRepository)
    {
        _recompensaRepository = recompensaRepository;
        _usuarioRepository = usuarioRepository;
        _usuarioRecompensaRepository = usuarioRecompensaRepository;
    }

    public Task<Recompensa> AddRecompensaAsync(Recompensa recompensa)
    {
        recompensa.Descripcion = recompensa.Descripcion.Trim();
        return _recompensaRepository.AddRecompensaAsync(recompensa);
    }

    public Task DeleteRecompensaAsync(int recompensaId)
    {
        return _recompensaRepository.DeleteRecompensaAsync(recompensaId);
    }

    public Task<IEnumerable<Recompensa>> GetAllRecompensaAsync()
    {
        return _recompensaRepository.GetAllRecompensaAsync();
    }

    public Task<Recompensa?> GetRecompensaByIdAsync(int recompensaId)
    {
        return _recompensaRepository.GetRecompensaByIdAsync(recompensaId);
    }

    public Task<Recompensa> UpdateRecompensaAsync(Recompensa recompensa)
    {
        recompensa.Descripcion = recompensa.Descripcion.Trim();
        return _recompensaRepository.UpdateRecompensaAsync(recompensa);
    }

    public async Task<AuthResult> CanjearRecompensaAsync(int usuarioId, int recompensaId)
    {
        var usuario = await _usuarioRepository.GetUsuarioByIdAsync(usuarioId);
        if (usuario is null)
        {
            return AuthResult.Fail("No se encontró el usuario.");
        }

        var recompensa = await _recompensaRepository.GetRecompensaByIdAsync(recompensaId);
        if (recompensa is null)
        {
            return AuthResult.Fail("No se encontró la recompensa seleccionada.");
        }

        if (await _usuarioRecompensaRepository.ExisteCanjeAsync(usuarioId, recompensaId))
        {
            return AuthResult.Fail("Ya canjeaste esta recompensa anteriormente.");
        }

        if (usuario.Puntos < recompensa.PuntosNecesarios)
        {
            return AuthResult.Fail($"No tienes puntos suficientes. Necesitas {recompensa.PuntosNecesarios} puntos.");
        }

        usuario.Puntos -= recompensa.PuntosNecesarios;

        try
        {
            await _usuarioRepository.UpdateUsuarioAsync(usuario);
            await _usuarioRecompensaRepository.AddUsuarioRecompensaAsync(new UsuarioRecompensa
            {
                IdUsuario = usuario.IdUsuario,
                IdRecompensa = recompensa.IdRecompensa,
                FechaCanje = DateTime.Now.Date
            });
        }
        catch (DbUpdateException)
        {
            return AuthResult.Fail("No se pudo realizar el canje. Revisa si la recompensa ya fue canjeada.");
        }

        return AuthResult.Ok(usuario, $"Recompensa canjeada correctamente: {recompensa.Descripcion}.");
    }
}
