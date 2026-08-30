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
        public List<T>? Results { get; set; } = new();

        public static ResultBase<T> FromResults(List<T> results)
            => new() { IsSuccess = true, Results = results ?? new() };
    }
}
