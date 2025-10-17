using Musify.DTOs.ArtistDTOs;
using Domain.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Musify.Validations
{
    public class ArtistControllerValidator
    {
        public static List<string> ValidateArtistCreate(ArtistCreateDTO dto)
        {
            var errors = new List<string>();

            if(dto == null)
            {
                errors.Add("DTO cannot be null.");
                return errors;
            }

            if (!dto.ActiveStart.HasValue)
                errors.Add("ActiveStart is required.");

            if (dto.ActiveEnd.HasValue)
            {
                if (dto.ActiveStart.Value > dto.ActiveEnd.Value)
                {
                    errors.Add("ActiveStart must be before ActiveEnd.");
                }
            }

            if (string.IsNullOrWhiteSpace(dto.Location))
                errors.Add("Type is required.");

            if (string.IsNullOrWhiteSpace(dto.StageName))
                errors.Add("StageName is required.");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                errors.Add("LastName is required.");

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                errors.Add("FirstName is required.");

            if (!dto.Birthday.HasValue)
                errors.Add("Birthday is required.");

            if(string.IsNullOrWhiteSpace(dto.ImageUrl))
                errors.Add("ImageUrl is required.");

            return errors;
        }


        public static List<string> ValidateArtistUpdate(ArtistUpdateDTO dto)
        {
            var errors = new List<string>();

            if (dto == null)
            {
                errors.Add("DTO cannot be null.");
                return errors;
            }

            if (!dto.ActiveStart.HasValue)
                errors.Add("ActiveStart is required.");

            if (dto.ActiveEnd.HasValue)
            {
                if (dto.ActiveStart.Value > dto.ActiveEnd.Value)
                {
                    errors.Add("ActiveStart must be before ActiveEnd.");
                }
            }

            if (dto.Id <= 0)
                errors.Add("Valid UserId is required.");
            
            if (string.IsNullOrWhiteSpace(dto.StageName))
                errors.Add("StageName is required.");

            if (string.IsNullOrWhiteSpace(dto.Location))
                errors.Add("Location is required.");

            if(string.IsNullOrEmpty(dto.ImageUrl))
                errors.Add("ImageUrl is required.");

            return errors;
        }

        public static List<string> ValidateBandCreation(BandCreateDTO dto)
        {
            var errors = new List<string>();

            if (dto == null)
            {
                errors.Add("DTO cannot be null.");
                return errors;
            }
            
            if (string.IsNullOrWhiteSpace(dto.BandName))
                errors.Add("BandName is required.");

            if (string.IsNullOrWhiteSpace(dto.Location))
                errors.Add("Location is required.");

            return errors;
        }

        public static List<string> ValidateBandUpdate(BandUpdateDTO dto)
        {
            var errors = new List<string>();
            if (dto == null)
            {
                errors.Add("DTO cannot be null.");
                return errors;
            }
            if (dto.Id <= 0)
                errors.Add("Valid UserId is required.");
            if (string.IsNullOrWhiteSpace(dto.BandName))
                errors.Add("BandName is required.");
            if (string.IsNullOrWhiteSpace(dto.Location))
                errors.Add("Location is required.");
            if (!dto.ActiveStart.HasValue)
                errors.Add("ActiveStart is required.");
            if (dto.ActiveEnd.HasValue)
            {
                if (dto.ActiveStart.Value > dto.ActiveEnd.Value)
                {
                    errors.Add("ActiveStart must be before ActiveEnd.");
                }
            }

            if(string.IsNullOrEmpty(dto.ImageUrl))
                errors.Add("ImageUrl is required.");

            return errors;
        }

    }
}
