using HospitalApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Application.Common
{
    public class ResultBase
    {
        public bool IsSuccess { get; set; }
        public List<string> Errors { get; set; } = new();
    }
    public class ResultBase<T> : ResultBase
    {
        public List<T>? Results { get; set; }

        public static ResultBase<T> FromResults(List<T> results,string errorMessage)
        {
            if (results.Count == 0)
                return new ResultBase<T>
                {
                    IsSuccess = false,
                    Errors = new() { errorMessage }
                };
            return new ResultBase<T>
            {
                IsSuccess = true,
                Results = results
            };
        }
    }
}
