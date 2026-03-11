using Grpc.Core;
using Google.Rpc;
using Google.Protobuf.WellKnownTypes;
using Google.Protobuf;
using GrpcStatus = Grpc.Core.Status;
using GoogleStatus=Google.Rpc.Status;

namespace DiscountService.Exceptions
{
    public static class GrpcErrorHelper
    {
        public static RpcException CreateValidationException(Dictionary<string, string> fieldErrors)
        {
            var fieldViolations = new List<BadRequest.Types.FieldViolation>();

            foreach (var error in fieldErrors)
            {
                fieldViolations.Add(new BadRequest.Types.FieldViolation
                {
                    Field = error.Key,
                    Description = error.Value
                });
            }
            //Now Add Bad Request
            var badRequest = new BadRequest();
            badRequest.FieldViolations.AddRange(fieldViolations);

            var status = new GoogleStatus
            {
                Code = (int)StatusCode.InvalidArgument,
                Message = "Validation Failed",
                Details = { Any.Pack(badRequest) }
            };

            var trailers = new Metadata
            {
                { "grpc-status-details-bin", status.ToByteArray() }
            };

            return new RpcException(new GrpcStatus(StatusCode.InvalidArgument, "Validation errors"), trailers);
        }
    }
}
