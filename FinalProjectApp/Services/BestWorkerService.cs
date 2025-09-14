using AutoMapper;
using FinalProjectApp.Data;
using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.BestWorker;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectApp.Services
{
	public class BestWorkerService : IBestWorkerService
	{
		private readonly AppDbContext _context;
		private readonly IMapper _mapper;

		public BestWorkerService(AppDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;

		}

        public async Task EditAsync(int id, BestWorkerEditVM request)
        {
            var dbBestWorker = await _context.BestWorkers.FirstOrDefaultAsync(m => m.Id == id);
            if (dbBestWorker == null) return; // tapılmadısa heç nə etmirik (və ya exception ata bilərik)

            _mapper.Map(request, dbBestWorker);

            await _context.SaveChangesAsync();
        }


        public async Task<BestWorkerVM> GetByIdAsync(int id)
		{
			var data = await _context.BestWorkers.FirstOrDefaultAsync(m => m.Id == id);
			return _mapper.Map<BestWorkerVM>(data);
		}

		public async Task<BestWorkerVM> GetDataAsync()
		{
			var data = await _context.BestWorkers.FirstOrDefaultAsync();

			return _mapper.Map<BestWorkerVM>(data);
		}
	}
}
