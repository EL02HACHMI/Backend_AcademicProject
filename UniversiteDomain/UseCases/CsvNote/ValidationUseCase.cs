using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions;

namespace UniversiteDomain.UseCases
{
    public class ValidationUseCase
    {
        private readonly IEtudiantRepository _etudiantRepository;
        private readonly IUeRepository _ueRepository;

        public ValidationUseCase(IEtudiantRepository etudiantRepository, IUeRepository ueRepository)
        {
            _etudiantRepository = etudiantRepository;
            _ueRepository = ueRepository;
        }

        public async Task<List<string>> ValidateAsync(IEnumerable<dynamic> records, long ueId)
        {
            var errors = new List<string>();

            // Vérifier si l'UE existe
            var ue = await _ueRepository.GetByIdAsync(ueId);
            if (ue == null)
            {
                errors.Add($"L'UE avec l'ID {ueId} n'existe pas.");
                return errors;
            }

            foreach (var record in records)
            {
                // Validation du numéro d'étudiant
                /*if (string.IsNullOrWhiteSpace(record.NumEtud))
                {
                    errors.Add("Numéro d'étudiant manquant.");
                    continue;
                }*/
                
                if (record.NumEtud == 0)
                {
                    errors.Add("Numéro d'étudiant manquant.");
                    continue;
                }


                // Vérifier si l'étudiant existe dans la base
                var etudiant = await _etudiantRepository.GetEtudiantsByUeIdAsync(Convert.ToInt64(record.NumEtud));
                if (etudiant == null)
                {
                    errors.Add($"L'étudiant avec le numéro {record.NumEtud} n'existe pas.");
                }

                double noteValue = record.Note;

                
                if (noteValue < 0 || noteValue > 20)
                {
                    errors.Add($"La note {noteValue} pour l'étudiant {record.NumEtud} est invalide (doit être entre 0 et 20).");
                }

                // Validation de la note
                /*if (!double.TryParse(record.Note, noteValue))
                {
                    errors.Add($"Note invalide pour l'étudiant {record.Id}. La note doit être un nombre.");
                    continue;
                }*/

                if (noteValue < 0 || noteValue > 20)
                {
                    errors.Add($"Note hors plage (0-20) pour l'étudiant {record.Id}.");
                }
            }

            return errors;
        }
    }
}
