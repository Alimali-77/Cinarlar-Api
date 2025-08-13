using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bilicisoft.Ozerka.OfferApp.Application.Wrappers
{
    public class ErrorResponse: BaseResponse
    {
        //public bool isSuccess { get; set; } = false;
        //public int statusCode { get; set; } = StatusCodes.Status500InternalServerError;

        public override string ToString()
        {
            var jsonSerializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
            return JsonConvert.SerializeObject(this, jsonSerializerSettings);
        }
    }

    public class ErrorServiceResponse : ErrorResponse
    {
        public string? ErrorMessage { get; set; }
    }

    public class ErrorValidationResponse : ErrorResponse
    {
        #region Eski
        //public int StatusCode { get; set; }

        //public override string ToString()
        //{
        //    return JsonConvert.SerializeObject(this);
        //}
        #endregion
    }

    public class ValidationErrorDetails : ErrorValidationResponse
    {
        public IEnumerable<string> Errors { get; set; }
    }

    public class ErrorDataResponse : ErrorResponse
    {
        public string? ErrorMessage { get; set; }
        public ErrorDataResponse Fail(string errorMessage, int statusCode)
        {
            return new ErrorDataResponse
            {
                IsSuccess = false,
                StatusCode = statusCode,
                ErrorMessage = errorMessage
            };
        }
    }
}
