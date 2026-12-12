using System;
using System.Collections.Generic;
using System.Linq;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public interface ICategoryService
    {
        List<CategoryItemDto> GetAllCategories(string search = null);
        SaveCategoryDto GetById(int id);
        ServiceResult<int> Create(SaveCategoryDto dto);
        ServiceResult<bool> Update(SaveCategoryDto dto);
        ServiceResult<bool> Delete(int id);

        List<SubCategoryItemDto> GetSubCategories(int? categoryId = null, string search = null);
        SaveSubCategoryDto GetSubCategoryById(int id);
        ServiceResult<int> CreateSubCategory(SaveSubCategoryDto dto);
        ServiceResult<bool> UpdateSubCategory(SaveSubCategoryDto dto);
        ServiceResult<bool> DeleteSubCategory(int id);
    }

    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<CategoryItemDto> GetAllCategories(string search = null)
        {
            var categories = _unitOfWork.Categories.GetAll().ToList();
            var activeJobIds = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted)
                .Select(j => j.Id)
                .ToHashSet();

            var jobCounts = _unitOfWork.JobCategories.GetAll()
                .Where(jc => activeJobIds.Contains(jc.JobId))
                .GroupBy(jc => jc.CategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            var alertCounts = _unitOfWork.CandidateJobAlerts.GetAll()
                .Where(a => a.CategoryId.HasValue)
                .GroupBy(a => a.CategoryId.Value)
                .ToDictionary(g => g.Key, g => g.Count());

            var subCounts = _unitOfWork.SubCategories.GetAll()
                .GroupBy(s => s.CategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            var list = categories.Select(c => new CategoryItemDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                JobCount = jobCounts.ContainsKey(c.Id) ? jobCounts[c.Id] : 0,
                AlertCount = alertCounts.ContainsKey(c.Id) ? alertCounts[c.Id] : 0,
                SubCategoryCount = subCounts.ContainsKey(c.Id) ? subCounts[c.Id] : 0
            });

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                list = list.Where(c =>
                    (!string.IsNullOrEmpty(c.Name) && c.Name.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(c.Description) && c.Description.ToLower().Contains(term)));
            }

            return list.OrderBy(c => c.Id).ToList();
        }

        public SaveCategoryDto GetById(int id)
        {
            var c = _unitOfWork.Categories.GetById(id);
            if (c == null) return null;
            return new SaveCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            };
        }

        public ServiceResult<int> Create(SaveCategoryDto dto)
        {
            var name = dto.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return ServiceResult<int>.Fail("Tên danh mục không được để trống.");

            bool exists = _unitOfWork.Categories.GetAll()
                .Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
            if (exists)
                return ServiceResult<int>.Fail($"Danh mục '{name}' đã tồn tại.");

            var entity = new Category
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
            };
            _unitOfWork.Categories.Add(entity);
            _unitOfWork.Complete();

            return ServiceResult<int>.Ok(entity.Id, $"Đã thêm mới danh mục '{entity.Name}'.");
        }

        public ServiceResult<bool> Update(SaveCategoryDto dto)
        {
            var entity = _unitOfWork.Categories.GetById(dto.Id);
            if (entity == null)
                return ServiceResult<bool>.Fail("Không tìm thấy danh mục cần sửa.");

            var name = dto.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return ServiceResult<bool>.Fail("Tên danh mục không được để trống.");

            bool exists = _unitOfWork.Categories.GetAll()
                .Any(c => c.Id != dto.Id && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
            if (exists)
                return ServiceResult<bool>.Fail($"Danh mục '{name}' đã tồn tại.");

            entity.Name = name;
            entity.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            _unitOfWork.Categories.Update(entity);
            _unitOfWork.Complete();

            return ServiceResult<bool>.Ok(true, $"Đã cập nhật danh mục '{entity.Name}'.");
        }

        public ServiceResult<bool> Delete(int id)
        {
            var entity = _unitOfWork.Categories.GetById(id);
            if (entity == null)
                return ServiceResult<bool>.Fail("Không tìm thấy danh mục cần xóa.");

            bool hasJobs = _unitOfWork.JobCategories.GetAll().Any(jc => jc.CategoryId == id);
            if (hasJobs)
                return ServiceResult<bool>.Fail($"Không thể xóa '{entity.Name}' vì đang có tin tuyển dụng gắn với danh mục này.");

            bool hasAlerts = _unitOfWork.CandidateJobAlerts.GetAll().Any(a => a.CategoryId == id);
            if (hasAlerts)
                return ServiceResult<bool>.Fail($"Không thể xóa '{entity.Name}' vì đang có đăng ký Job Alert sử dụng danh mục này.");

            bool hasExpectations = _unitOfWork.CandidateCareerExpectations.GetAll().Any(e => e.DesiredCategoryId == id);
            if (hasExpectations)
                return ServiceResult<bool>.Fail($"Không thể xóa '{entity.Name}' vì đang có hồ sơ ứng viên chọn ngành nghề kỳ vọng này.");

            bool hasSubs = _unitOfWork.SubCategories.GetAll().Any(s => s.CategoryId == id);
            if (hasSubs)
                return ServiceResult<bool>.Fail($"Không thể xóa '{entity.Name}' vì đang có Sub-category trực thuộc. Hãy xóa các Sub-category trước.");

            _unitOfWork.Categories.Remove(entity);
            _unitOfWork.Complete();

            return ServiceResult<bool>.Ok(true, $"Đã xóa danh mục '{entity.Name}'.");
        }

        public List<SubCategoryItemDto> GetSubCategories(int? categoryId = null, string search = null)
        {
            var cats = _unitOfWork.Categories.GetAll().ToDictionary(c => c.Id, c => c.Name);
            var subs = _unitOfWork.SubCategories.GetAll().ToList();

            var activeJobIds = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted)
                .Select(j => j.Id)
                .ToHashSet();

            var jobCounts = _unitOfWork.JobSubCategories.GetAll()
                .Where(jsc => activeJobIds.Contains(jsc.JobId))
                .GroupBy(jsc => jsc.SubCategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            var alertCounts = _unitOfWork.CandidateJobAlerts.GetAll()
                .Where(a => a.SubCategoryId.HasValue)
                .GroupBy(a => a.SubCategoryId.Value)
                .ToDictionary(g => g.Key, g => g.Count());

            var query = subs.Select(s => new SubCategoryItemDto
            {
                Id = s.Id,
                CategoryId = s.CategoryId,
                CategoryName = cats.ContainsKey(s.CategoryId) ? cats[s.CategoryId] : "N/A",
                Name = s.Name,
                Description = s.Description,
                JobCount = jobCounts.ContainsKey(s.Id) ? jobCounts[s.Id] : 0,
                AlertCount = alertCounts.ContainsKey(s.Id) ? alertCounts[s.Id] : 0
            });

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(s => s.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.Name) && s.Name.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(s.CategoryName) && s.CategoryName.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(s.Description) && s.Description.ToLower().Contains(term)));
            }

            return query.OrderBy(s => s.CategoryId).ThenBy(s => s.Id).ToList();
        }

        public SaveSubCategoryDto GetSubCategoryById(int id)
        {
            var s = _unitOfWork.SubCategories.GetById(id);
            if (s == null) return null;
            return new SaveSubCategoryDto
            {
                Id = s.Id,
                CategoryId = s.CategoryId,
                Name = s.Name,
                Description = s.Description
            };
        }

        public ServiceResult<int> CreateSubCategory(SaveSubCategoryDto dto)
        {
            var parent = _unitOfWork.Categories.GetById(dto.CategoryId);
            if (parent == null) return ServiceResult<int>.Fail("Danh mục cha không tồn tại.");

            var name = dto.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return ServiceResult<int>.Fail("Tên Sub-category không được để trống.");

            bool exists = _unitOfWork.SubCategories.GetAll()
                .Any(s => s.CategoryId == dto.CategoryId && string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
            if (exists)
                return ServiceResult<int>.Fail($"Sub-category '{name}' đã tồn tại trong danh mục '{parent.Name}'.");

            var entity = new SubCategory
            {
                CategoryId = dto.CategoryId,
                Name = name,
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
            };
            _unitOfWork.SubCategories.Add(entity);
            _unitOfWork.Complete();

            return ServiceResult<int>.Ok(entity.Id, $"Đã thêm Sub-category '{entity.Name}' vào '{parent.Name}'.");
        }

        public ServiceResult<bool> UpdateSubCategory(SaveSubCategoryDto dto)
        {
            var entity = _unitOfWork.SubCategories.GetById(dto.Id);
            if (entity == null) return ServiceResult<bool>.Fail("Không tìm thấy Sub-category.");

            var parent = _unitOfWork.Categories.GetById(dto.CategoryId);
            if (parent == null) return ServiceResult<bool>.Fail("Danh mục cha không tồn tại.");

            var name = dto.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return ServiceResult<bool>.Fail("Tên Sub-category không được để trống.");

            bool exists = _unitOfWork.SubCategories.GetAll()
                .Any(s => s.Id != dto.Id && s.CategoryId == dto.CategoryId && string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
            if (exists)
                return ServiceResult<bool>.Fail($"Sub-category '{name}' đã tồn tại trong danh mục '{parent.Name}'.");

            entity.CategoryId = dto.CategoryId;
            entity.Name = name;
            entity.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            _unitOfWork.SubCategories.Update(entity);
            _unitOfWork.Complete();

            return ServiceResult<bool>.Ok(true, $"Đã cập nhật Sub-category '{entity.Name}'.");
        }

        public ServiceResult<bool> DeleteSubCategory(int id)
        {
            var entity = _unitOfWork.SubCategories.GetById(id);
            if (entity == null) return ServiceResult<bool>.Fail("Không tìm thấy Sub-category cần xóa.");

            if (_unitOfWork.JobSubCategories.GetAll().Any(jsc => jsc.SubCategoryId == id))
                return ServiceResult<bool>.Fail($"Không thể xóa '{entity.Name}' vì đang có tin tuyển dụng gắn chuyên môn này.");

            if (_unitOfWork.CandidateJobAlerts.GetAll().Any(a => a.SubCategoryId == id))
                return ServiceResult<bool>.Fail($"Không thể xóa '{entity.Name}' vì đang có Job Alert sử dụng chuyên môn này.");

            if (_unitOfWork.CandidateCareerExpectations.GetAll().Any(e => e.DesiredSubCategoryId == id))
                return ServiceResult<bool>.Fail($"Không thể xóa '{entity.Name}' vì đang có hồ sơ ứng viên chọn chuyên môn này.");

            _unitOfWork.SubCategories.Remove(entity);
            _unitOfWork.Complete();
            return ServiceResult<bool>.Ok(true, $"Đã xóa Sub-category '{entity.Name}'.");
        }
    }
}
