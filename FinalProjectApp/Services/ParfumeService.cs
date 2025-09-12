using AutoMapper;
using FinalProjectApp.Data;
using FinalProjectApp.Helpers.Extensions;
using FinalProjectApp.Models;
using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.Parmufer;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectApp.Services
{
	public class ParfumeService : IParfumeService
	{
		private readonly AppDbContext _context;
		private readonly IMapper _mapper;
		private readonly IWebHostEnvironment _env;
		public ParfumeService(AppDbContext context, IMapper mapper, IWebHostEnvironment env)
		{
			_context = context;
			_mapper = mapper;
			_env = env;
		}
		public async Task EditAsync(ParfumerEditVM request)
		{
			string fileName;

			if (request.Photo is not null)
			{
				string oldPath = _env.GetFilePath("assets/img", request.Image);
				fileName = $"{Guid.NewGuid()}-{request.Photo.FileName}";
				string newPath = _env.GetFilePath("assets/img", fileName);

				if (File.Exists(oldPath))
				{
					File.Delete(oldPath);
				}

				await request.Photo.SaveFileAsync(newPath);

			}
			else
			{
				fileName = request.Image;
			}

			Parfumer dbParfumer = await _context.Parfumers.FirstOrDefaultAsync(m => m.Id == request.Id);


			_mapper.Map(request, dbParfumer);

			dbParfumer.Image = fileName;

			_context.Parfumers.Update(dbParfumer);

			await _context.SaveChangesAsync();
		}

		public async Task<ParfumerVM> GetByIdAsync(int id)
		{
			Parfumer data = await _context.Parfumers.FirstOrDefaultAsync(m => m.Id == id);
			return _mapper.Map<ParfumerVM>(data);
		}

		public async Task<ParfumerVM> GetDataAsync()
		{
			var data = await _context.Parfumers.FirstOrDefaultAsync();

			return _mapper.Map<ParfumerVM>(data);
		}
	}
}
