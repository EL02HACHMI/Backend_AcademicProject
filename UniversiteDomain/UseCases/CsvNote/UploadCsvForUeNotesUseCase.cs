using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions;

namespace UniversiteDomain.UseCases
{
    public class UploadCsvForUeNotesUseCase
    {
        private readonly INoteRepository _noteRepository;
        private readonly ValidationUseCase _validationUseCase;

        public UploadCsvForUeNotesUseCase(INoteRepository noteRepo, ValidationUseCase validationUseCase)
        {
            _noteRepository = noteRepo;
            _validationUseCase = validationUseCase;
        }

        public async Task ExecuteAsync(Stream csvStream, long ueId)
        {
            List<UeNoteCsvModel> records;

            using (var reader = new StreamReader(csvStream))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Context.RegisterClassMap<UeNoteCsvMap>();
                try
                {
                    records = csv.GetRecords<UeNoteCsvModel>().ToList();
                }
                catch (Exception ex)
                {
                    throw new CsvProcessingException($"Erreur de lecture du fichier CSV : {ex.Message}");
                }
            }

            // Vérification si le fichier est vide
            if (records == null || !records.Any())
            {
                throw new CsvProcessingException("Le fichier CSV est vide ou mal formaté.");
            }

            // Validation des données
            var validationErrors = await _validationUseCase.ValidateAsync(records, ueId);
            if (validationErrors.Any())
            {
                throw new CsvProcessingException(string.Join("; ", validationErrors));
            }

            // Enregistrement des notes
            foreach (var record in records)
            {
                try
                {
                    long etudiantId = record.NumEtud;
                    double noteValue = record.Note;

                    if (noteValue < 0 || noteValue > 20)
                    {
                        throw new NoteFormatException($"Note invalide pour l'étudiant {etudiantId} : {noteValue} (doit être entre 0 et 20).");
                    }

                    var note = new Note
                    {
                        EtudiantId = etudiantId,
                        UeId = ueId,
                        Valeur = (float)noteValue
                    };

                    await _noteRepository.SaveOrUpdateAsync(note);
                }
                catch (Exception ex)
                {
                    throw new CsvProcessingException($"Erreur lors du traitement des notes : {ex.Message}");
                }
            }
        }
    }
}