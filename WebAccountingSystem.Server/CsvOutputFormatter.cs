using AccountingSystem.DTOs;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using System.Text;

namespace AccountingSystem
{

    public class CsvOutputFormatter : TextOutputFormatter
    {
        public CsvOutputFormatter()
        {
            SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("text/csv"));
            SupportedEncodings.Add(Encoding.UTF8);
            SupportedEncodings.Add(Encoding.Unicode);
        }

        protected override bool CanWriteType(Type? type)
        {
            if (type != null && (typeof(BaseDto).IsAssignableFrom(type)
                || typeof(IEnumerable<BaseDto>).IsAssignableFrom(type)))
            {
                return base.CanWriteType(type);
            }

            return false;
        }

        public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context,
            Encoding selectedEncoding)
        {
            if (context.Object == null) throw new ArgumentNullException(nameof(context.Object));
            var response = context.HttpContext.Response;
            var buffer = new StringBuilder();

            if (context.Object is IEnumerable<BaseDto>)
            {
                foreach (var company in (IEnumerable<BaseDto>)context.Object)
                {
                    FormatCsv(buffer, company);
                }
            }
            else
            {
                FormatCsv(buffer, (BaseDto)context.Object);
            }

            await response.WriteAsync(buffer.ToString(), selectedEncoding);
        }

        private static void FormatCsv(StringBuilder buffer, BaseDto dto)
        {
            // Preserve the CSV column order after moving Id and Notes to individual DTOs.
            var properties = dto.GetType().GetProperties()
                .Where(property => property.Name != nameof(BaseDto.CreatedUserName))
                .OrderBy(property => property.Name switch
                {
                    nameof(BaseDto.CreatedUserId) => 1,
                    "Id" => 2,
                    "Notes" => 3,
                    _ => 0,
                });

            var values = properties.Select(p => p.GetValue(dto)?.ToString());

            buffer.AppendLine(string.Join(",", values));
        }

    }
}
