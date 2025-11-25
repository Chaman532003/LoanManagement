using Tesseract;
using LoanManagement.BusinessLogic.DTOs.Common;
using LoanManagement.BusinessLogic.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace LoanManagement.BusinessLogic.Services
{
    public class OcrService : IOcrService
    {
        private readonly ILogger<OcrService> _logger;
        private readonly string _tessDataPath;

        public OcrService(ILogger<OcrService> logger)
        {
            _logger = logger;
            _tessDataPath = Path.Combine(Directory.GetCurrentDirectory(), "tessdata");
        }

        public async Task<AadhaarDataDto> ExtractAadhaarDataAsync(byte[] imageData)
        {
            try
            {
                using var engine = new TesseractEngine(_tessDataPath, "eng", EngineMode.Default);
                using var img = Pix.LoadFromMemory(imageData);
                using var page = engine.Process(img);
                
                var text = page.GetText();
                _logger.LogInformation("Aadhaar OCR extraction completed");

                return new AadhaarDataDto
                {
                    AadhaarNumber = ExtractAadhaarNumber(text),
                    Name = ExtractName(text),
                    DateOfBirth = ExtractDateOfBirth(text),
                    Gender = ExtractGender(text),
                    Address = ExtractAddress(text)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting Aadhaar data");
                throw;
            }
        }

        public async Task<PanDataDto> ExtractPanDataAsync(byte[] imageData)
        {
            try
            {
                using var engine = new TesseractEngine(_tessDataPath, "eng", EngineMode.Default);
                using var img = Pix.LoadFromMemory(imageData);
                using var page = engine.Process(img);
                
                var text = page.GetText();
                _logger.LogInformation("PAN OCR extraction completed");

                return new PanDataDto
                {
                    PanNumber = ExtractPanNumber(text),
                    Name = ExtractName(text),
                    FatherName = ExtractFatherName(text),
                    DateOfBirth = ExtractDateOfBirth(text)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting PAN data");
                throw;
            }
        }

        private string ExtractAadhaarNumber(string text)
        {
            // Multiple patterns for Aadhaar number
            var patterns = new[]
            {
                @"\b\d{4}\s?\d{4}\s?\d{4}\b",
                @"\b\d{12}\b",
                @"Aadhaar\s*:?\s*(\d{4}\s?\d{4}\s?\d{4})",
                @"UID\s*:?\s*(\d{4}\s?\d{4}\s?\d{4})"
            };
            
            foreach (var pattern in patterns)
            {
                var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    var number = match.Groups.Count > 1 ? match.Groups[1].Value : match.Value;
                    number = Regex.Replace(number, @"\D", ""); // Remove non-digits
                    if (number.Length == 12) return number;
                }
            }
            return string.Empty;
        }

        private string ExtractPanNumber(string text)
        {
            var pattern = @"\b[A-Z]{5}\d{4}[A-Z]\b";
            var match = Regex.Match(text, pattern);
            return match.Success ? match.Value : string.Empty;
        }

        private string ExtractName(string text)
        {
            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var excludeWords = new[] { "government", "india", "unique", "identification", "authority", "male", "female", "dob", "address" };
            
            foreach (var line in lines)
            {
                var cleanLine = line.Trim();
                if (cleanLine.Length > 3 && cleanLine.Length < 50 &&
                    !excludeWords.Any(word => cleanLine.ToLower().Contains(word)) &&
                    !Regex.IsMatch(cleanLine, @"\d{4}") && // No 4+ digit numbers
                    Regex.IsMatch(cleanLine, @"^[a-zA-Z\s.'-]+$")) // Only name characters
                {
                    return cleanLine;
                }
            }
            return string.Empty;
        }

        private DateTime? ExtractDateOfBirth(string text)
        {
            var patterns = new[]
            {
                @"DOB\s*:?\s*(\d{2}[/-]\d{2}[/-]\d{4})",
                @"Birth\s*:?\s*(\d{2}[/-]\d{2}[/-]\d{4})",
                @"\b(\d{2}[/-]\d{2}[/-]\d{4})\b",
                @"\b(\d{4}[/-]\d{2}[/-]\d{2})\b"
            };

            foreach (var pattern in patterns)
            {
                var matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase);
                foreach (Match match in matches)
                {
                    var dateStr = match.Groups.Count > 1 ? match.Groups[1].Value : match.Value;
                    if (DateTime.TryParse(dateStr, out var date) && date.Year > 1900 && date.Year < DateTime.Now.Year)
                    {
                        return date;
                    }
                }
            }
            return null;
        }

        private string ExtractGender(string text)
        {
            if (text.ToLower().Contains("male") && !text.ToLower().Contains("female"))
                return "Male";
            if (text.ToLower().Contains("female"))
                return "Female";
            return string.Empty;
        }

        private string ExtractAddress(string text)
        {
            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var addressLines = new List<string>();
            
            bool foundAddress = false;
            foreach (var line in lines)
            {
                if (foundAddress || line.ToLower().Contains("address") || 
                    Regex.IsMatch(line, @"\d{6}")) // PIN code
                {
                    foundAddress = true;
                    if (!string.IsNullOrWhiteSpace(line))
                        addressLines.Add(line.Trim());
                }
            }
            
            return string.Join(", ", addressLines.Take(3));
        }

        private string ExtractFatherName(string text)
        {
            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length - 1; i++)
            {
                if (lines[i].ToLower().Contains("father") || lines[i].ToLower().Contains("s/o"))
                {
                    return lines[i + 1].Trim();
                }
            }
            return string.Empty;
        }
    }
}