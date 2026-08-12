using Grpc.Core;
using GrpcServerVentasCibertec.Data;
using GrpcServerVentasCibertec.Models;
using GrpcServerVentasCibertec.Protos;
using Microsoft.EntityFrameworkCore;
namespace GrpcServerVentasCibertec.Services
{
    public class CategoryService : Categoria.CategoriaBase
    {

        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public override async Task<CategoriaResponse> CrearCategoria(
            CategoriaRequest request, ServerCallContext context)
        {
            var category = new Category
            {
                Categoryname = request.Name,
                Description = request.Description
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return new CategoriaResponse
            {
                Id = category.Categoryid,
                Name = category.Categoryname,
                Description = category.Description,
            };
        }

        public override async Task<CategoriaResponse> ActualizarCategoria(
            CategoriaRequest request, ServerCallContext context)
        {
            var category = await _context.Categories.FindAsync(request.Id);
            if (category == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound,
                    "Categoria no encontrada"));
            }
            category.Categoryname = request.Name;
            category.Description = request.Description;
            await _context.SaveChangesAsync();
            return new CategoriaResponse
            {
                Id = category.Categoryid,
                Name = category.Categoryname,
                Description = category.Description,
            };
        }

        public override async Task<CategoriaResponse> ObtenerCategoria(CategoriaRequest request, ServerCallContext context)
        {
            var category = await _context.Categories.FindAsync(request.Id);
            if (category == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound,
                    "Categoria no encontrada"));
            }
            return new CategoriaResponse
            {
                Id = category.Categoryid,
                Name = category.Categoryname,
                Description = category.Description,
            };
        }

        public override async Task ListarCategoria(
            CategoriaRequest request,
            IServerStreamWriter<CategoriaResponse> responseStream,
            ServerCallContext context)
        {
            var categories = await _context.Categories.ToListAsync();
            foreach (var category in categories)
            {
                await responseStream.WriteAsync(
                    new CategoriaResponse
                    {
                        Id = category.Categoryid,
                        Name = category.Categoryname,
                        Description = category.Description,
                    });
            }
        }
    }
}
