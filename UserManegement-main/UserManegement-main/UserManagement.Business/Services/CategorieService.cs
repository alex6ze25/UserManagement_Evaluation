using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Core.Interfaces.Services;
using UserManagement.Data.Context;

namespace UserManagement.Business.Services
{
    public class CategorieService : ICategorieService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategorieService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategorieDto>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return _mapper.Map<IEnumerable<CategorieDto>>(categories);
        }

        public async Task<CategorieDto?> GetByIdAsync(int id)
        {
            var categorie = await _unitOfWork.Categories.GetByIdAsync(id);
            return categorie == null ? null : _mapper.Map<CategorieDto>(categorie);
        }

        public async Task<CategorieDto> CreateAsync(CreateCategorieDto dto)
        {
            var categorie = new Categorie
            {
                Nom = dto.Nom,
                Description = dto.Description ?? string.Empty,
                Icone = dto.Icone ?? string.Empty,
                DateCreation = DateTime.Now,
                Actif = true
            };

            await _unitOfWork.Categories.AddAsync(categorie);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CategorieDto>(categorie);
        }

        public async Task<CategorieDto?> UpdateAsync(int id, UpdateCategorieDto dto)
        {
            var categorie = await _unitOfWork.Categories.GetByIdAsync(id);
            if (categorie == null || !categorie.Actif) return null;

            if (!string.IsNullOrWhiteSpace(dto.Nom))
                categorie.Nom = dto.Nom;
            if (!string.IsNullOrWhiteSpace(dto.Description))
                categorie.Description = dto.Description;

            _unitOfWork.Categories.Update(categorie);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<CategorieDto>(categorie);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categorie = await _unitOfWork.Categories.GetByIdAsync(id);
            if (categorie == null || !categorie.Actif) return false;

            categorie.Actif = false;
            _unitOfWork.Categories.Update(categorie);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }

}
