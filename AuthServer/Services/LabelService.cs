using Microsoft.EntityFrameworkCore;
using AuthServer.Data;
using AuthServer.Models;

namespace AuthServer.Services
{
    public interface ILabelService
    {
        Task<LabelResponse> GetLabelsAsync(int userId);
        Task<LabelResponse> CreateLabelAsync(int userId, CreateLabelRequest request);
        Task<LabelResponse> DeleteLabelAsync(int userId, int labelId);
    }

    public class LabelService : ILabelService
    {
        private readonly AppDbContext _context;

        public LabelService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LabelResponse> GetLabelsAsync(int userId)
        {
            // Get system labels and user's custom labels
            var labels = await _context.TransactionLabels
                .Where(l => l.IsSystem || l.UserId == userId)
                .OrderBy(l => l.IsSystem ? 0 : 1)
                .ThenBy(l => l.LabelName)
                .ToListAsync();

            return new LabelResponse
            {
                Success = true,
                Message = "Labels retrieved successfully",
                Labels = labels.Select(MapToDto).ToList()
            };
        }

        public async Task<LabelResponse> CreateLabelAsync(int userId, CreateLabelRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.LabelName))
            {
                return new LabelResponse { Success = false, Message = "Label name is required" };
            }

            // Check if label name already exists for this user
            var exists = await _context.TransactionLabels
                .AnyAsync(l => l.LabelName == request.LabelName && 
                              (l.IsSystem || l.UserId == userId));

            if (exists)
            {
                return new LabelResponse { Success = false, Message = "Label name already exists" };
            }

            var label = new TransactionLabel
            {
                UserId = userId,
                LabelName = request.LabelName,
                Description = request.Description,
                IconName = request.IconName,
                ColorCode = request.ColorCode,
                IsSystem = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.TransactionLabels.Add(label);
            await _context.SaveChangesAsync();

            return new LabelResponse
            {
                Success = true,
                Message = "Label created successfully",
                Label = MapToDto(label)
            };
        }

        public async Task<LabelResponse> DeleteLabelAsync(int userId, int labelId)
        {
            var label = await _context.TransactionLabels
                .Include(l => l.Transactions)
                .FirstOrDefaultAsync(l => l.Id == labelId && l.UserId == userId && !l.IsSystem);

            if (label == null)
            {
                return new LabelResponse { Success = false, Message = "Label not found or cannot be deleted" };
            }

            if (label.Transactions.Any())
            {
                return new LabelResponse 
                { 
                    Success = false, 
                    Message = "Cannot delete label with existing transactions" 
                };
            }

            _context.TransactionLabels.Remove(label);
            await _context.SaveChangesAsync();

            return new LabelResponse
            {
                Success = true,
                Message = "Label deleted successfully"
            };
        }

        private LabelDto MapToDto(TransactionLabel label)
        {
            return new LabelDto
            {
                Id = label.Id,
                LabelName = label.LabelName,
                Description = label.Description,
                IconName = label.IconName,
                ColorCode = label.ColorCode,
                IsSystem = label.IsSystem
            };
        }
    }
}