using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ResultPattern
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T Data { get; }
        public string Error { get; }
        public bool IsFailure => !IsSuccess;

        protected Result(bool isSuccess, T data, string error)
        {
            if (isSuccess && error != string.Empty)
                throw new InvalidOperationException();
            if (!isSuccess && error == string.Empty)
                throw new InvalidOperationException();

            IsSuccess = isSuccess;
            Data = data;
            Error = error;
        }

        public static Result<T> Success(T data) => new Result<T>(true, data, string.Empty);
        public static Result<T> Failure(string error) => new Result<T>(false, default, error);
    }

    public class Result : Result<string>
    {
        protected Result(bool isSuccess, string error) : base(isSuccess, null, error) { }
        public static Result Success() => new Result(true, string.Empty);
        public static new Result Failure(string error) => new Result(false, error);
    }
    
}
