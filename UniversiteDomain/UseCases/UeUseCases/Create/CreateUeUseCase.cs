using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;


namespace UniversiteDomain.UseCases.UeUseCases.Create;

public class CreateUeUseCase(IUeRepository ueRepository)
{
    public async Task<Ue> ExecuteAsync(string numUe, string intitule)
    {
        var ue = new Ue{NumeroUe = numUe, Intitule = intitule};
        return await ExecuteAsync(ue);
    }

    public async Task<Ue> ExecuteAsync(Ue ue)
    {
        await CheckBusinessRules(ue);
        Ue newUe = await ueRepository.CreateAsync(ue);
        await ueRepository.SaveChangesAsync();
        return newUe;
    }

    private async Task CheckBusinessRules(Ue ue)
    {
        ArgumentNullException.ThrowIfNull(ue);
        ArgumentNullException.ThrowIfNull(ue.NumeroUe);
        ArgumentNullException.ThrowIfNull(ue.Intitule);
        ArgumentNullException.ThrowIfNull(ueRepository);
        
        // On recherche une UE avec le même numéro
        List<Ue> existe = await ueRepository.FindByConditionAsync(e=>e.NumeroUe.Equals(ue.NumeroUe));
        
        if (existe is {Count:>0}) throw new DuplicateNumUeException(ue.NumeroUe+ " - ce numéro d'UE est déjà affecté");
        if (ue.Intitule.Length < 3) throw new InvalidIntituleUeException(ue.Intitule+ " - L'intitulé d'une UE doit contenir plus de 3 caractères");
    }
}