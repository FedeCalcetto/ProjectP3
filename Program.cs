using Microsoft.EntityFrameworkCore;
using Obligatorio.EntityFrameWork;
using Obligatorio.EntityFrameWork.Repositorios;
using Obligatorio.LogicaAplication.CasoDeUso;
using Obligatorio.LogicaAplication.Interface;
using Obligatorio.LogicaNegocio.Interface.Repositorio;
using Obligatorio.LogicaNegocio.Interface.Seguridad;
using Obligatorio.SeguridadEncriptacion;
using Programacion3_Obligatorio.Servicios;

namespace Programacion3_Obligatorio
{
    public class Program
    {
        public static void Main(string[] args)
        {



            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<ObligatorioDBContext>(
                options => options.UseSqlServer(builder.Configuration.GetConnectionString("Obligatorio26")));
            // Repositorio
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ObligatorioDBContext>();
            builder.Services.AddScoped<IUsuarioRepositorio, UsuarioEFRepositorio>();
            builder.Services.AddScoped<IArticuloRepositorio, ArticuloEFRepositorio>();
            builder.Services.AddScoped<IClienteRepositorio, ClienteEFRepositorio>();
            builder.Services.AddScoped<IPedidoRepositorio, PedidoEFRepositorio>();
            builder.Services.AddScoped<ITipoMovimientoRepositorio, TipoMovimientoEFRepositorio>();
            builder.Services.AddScoped<IMovimientoStockRepositorio, MovimientoStockEFRepsoitorio>();
            //Casos de Uso
            builder.Services.AddScoped<IAgregarUsuario, AgregarCasoDeUsoUsuario>();
            builder.Services.AddScoped<IBuscarUsuarioEmail, BuscarUsuarioEmailCasoDeUso>();
            builder.Services.AddScoped<IEditarUsuario, EditarCasoDeUsoUsuario>();
            builder.Services.AddScoped<IEliminarUsuario, EliminarCasoDeUsoUsuario>();
            builder.Services.AddScoped<IObtenerUsuario, ObtenerUsuarioCasoDeUso>();
            builder.Services.AddScoped<IObtenerUsuarios, ObtenerUsuariosCasoDeUso>();
            builder.Services.AddScoped<IAgregarArticulo, AgregarCasoDeUsoArticulo>();
            builder.Services.AddScoped<IEditarArticulo, EditarCasoDeUsoArticulo>();
            builder.Services.AddScoped<IEliminarArticulo, EliminarCasoDeUsoArticulo>();
            builder.Services.AddScoped<IObtenerArticulo, ObtenerArticuloCasoDeUso>();
            builder.Services.AddScoped<IObtenerArticulos, ObtenerArticulosCasoDeUso>();
            builder.Services.AddScoped<IAgregarCliente, AgregarCasoDeUsoCliente>();
            builder.Services.AddScoped<IEditarCliente, EditarCasoDeUsoCliente>();
            builder.Services.AddScoped<IEliminarCliente, EliminarCasoDeUsoCliente>();
            builder.Services.AddScoped<IObtenerCliente, ObtenerClienteCasoDeUso>();
            builder.Services.AddScoped<IObtenerClientes, ObtenerClientesCasoDeUso>();
            builder.Services.AddScoped<IAgregarPedido, AgregarCasoDeUsoPedido>();
            builder.Services.AddScoped<IEditarPedido, EditarCasoDeUsoPedido>();
            builder.Services.AddScoped<IEliminarPedido, EliminarCasoDeUsoPedido>();
            builder.Services.AddScoped<IObtenerPedido, ObtenerPedidoCasoDeUso>();
            builder.Services.AddScoped<IObtenerPedidos, ObtenerPedidosCasoDeUso>();
            builder.Services.AddScoped<IClienteFiltradoPorNombre, ClienteFiltradoPorNombreCasoDeUso>();
            builder.Services.AddScoped<IPedidosMayoresAMonto, PedidosMayoresAMontoCasoDeUso>();
            builder.Services.AddScoped<IBuscarUsuarios, BuscarUsuariosCasoDeUso>();
            builder.Services.AddScoped<IArticulosOrdenados, ArticulosOrdenadosCasoDeUso>();
            builder.Services.AddScoped<IPedidosAanular, PedidosAanularCasoDeUso>();
            builder.Services.AddScoped<IAnularPedido, AnularPedidoCasoDeUso>();
            builder.Services.AddScoped<IPedidosAnulados, PedidosAnuladosCasoDeUso>();
            builder.Services.AddScoped<IAgregarTipoMovimiento, AgregarTipoMovimientoCasoDeUso>();
            builder.Services.AddScoped<IObtenerTipoMovimiento, ObtenerTipoMovimientoCasoDeUso>();
            builder.Services.AddScoped<IObtenerTodosTipoMovimiento, ObtenerTodosTipoMovimientoCasoDeUso>();
            builder.Services.AddScoped<IEliminarTipoMovimiento, EliminarTipoMovimientoCasoDeUso>();
            builder.Services.AddScoped<IMovimientoExiste, MovimientoExisteCasoDeUso>();
            builder.Services.AddScoped<IEditarTipoMovimiento, EditarTipoMovimientoCasoDeUso>();
            builder.Services.AddScoped<IRegistrarUsuario, RegistrarUsuarioCasoDeUso>();
            builder.Services.AddScoped<IAgregarMovimientoStock, AgregarMovimientoStockCasoDeUso>();
            builder.Services.AddScoped<IAltaMovimientoStock, AltaMovimientoStockCasoDeUso>();
            builder.Services.AddScoped<IObtenerMovimientoStock, ObtenerMovimientoStockCasoDeUso>();
            builder.Services.AddScoped<IObtenerTodosMovimientoStock, ObtenerTodosMovimientoStockCasoDeUso>();
            builder.Services.AddScoped<IListadoMovimientos, ListadoMovimientosCasoDeUso>();
            builder.Services.AddScoped<IArticulosEnMovimiento, ArticuloEnMovimientoCasoDeUso>();
            builder.Services.AddScoped<IResumenAnual, ResumenAnualCasoDeUso>();
            builder.Services.AddScoped<IMovimientosPaginacion, MovimientosPaginacionCasoDeUso>();


            //Seguridad
            builder.Services.AddScoped<ISeguridad, ManejadorDeSeguridad>();

            //Servicios
            builder.Services.AddScoped<IUsuarioHttpClient, UsuarioHttpClient>();
            builder.Services.AddScoped<IMovimientoStockHttpClient, MovimientoStockHttpClient>();
            builder.Services.AddScoped<IArticuloHttpClient, ArticuloHttpClient>();
            builder.Services.AddScoped<ITipoHttpClientcs, TipoHttpClient>();
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddControllersWithViews();

            builder.Services.AddHttpClient("UsuarioWebApi", opciones =>
            {
                opciones.BaseAddress = new Uri(builder.Configuration.GetSection("AppSettings:UsuarioUrl").Value!);
            });
            builder.Services.AddHttpClient("MovimientoStockWebApi", opciones =>
            {
                opciones.BaseAddress = new Uri(builder.Configuration.GetSection("AppSettings:MovimientoStockUrl").Value!);
            });
            builder.Services.AddHttpClient("ArticuloWebApi", opciones =>
            {
                opciones.BaseAddress = new Uri(builder.Configuration.GetSection("AppSettings:ArticuloUrl").Value!);
            });
            builder.Services.AddHttpClient("TipoWebApi", opciones =>
            {
                opciones.BaseAddress = new Uri(builder.Configuration.GetSection("AppSettings:TiposDeMovimientosUrl").Value!);
            });


            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            }
              );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();
            app.UseSession();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Login}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
