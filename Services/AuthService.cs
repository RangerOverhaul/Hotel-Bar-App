using BCrypt.Net;
using HotelApp.Data;
using HotelApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace HotelApp.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        // Usuario activo en la sesión
        public User? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;
        public bool IsAdmin => CurrentUser?.IsAdmin ?? false;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────
        // Verifica si existe algún Admin en la DB
        // Si no existe → primer inicio
        // ─────────────────────────────────────────
        public async Task<bool> HasAdminAsync()
        {
            return await _context.Users.AnyAsync(u => u.IsAdmin);
        }

        // ─────────────────────────────────────────
        // Crea el usuario Admin en el primer inicio
        // ─────────────────────────────────────────
        public async Task<(bool Success, string Message)> CreateAdminAsync(
            string nombre,
            string cedula,
            string telefono,
            string contrasena)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(nombre))
                return (false, "El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(cedula))
                return (false, "La cédula es obligatoria.");

            if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 6)
                return (false, "La contraseña debe tener al menos 6 caracteres.");

            // Verificar que no exista ya un Admin (seguridad extra)
            if (await HasAdminAsync())
                return (false, "Ya existe un administrador registrado.");

            var admin = new User
            {
                Nombre = nombre.Trim(),
                Cedula = cedula.Trim(),
                Telefono = telefono.Trim(),
                Contrasena = BCrypt.Net.BCrypt.HashPassword(contrasena),
                IsAdmin = true,
                LastLogin = null
            };

            _context.Users.Add(admin);
            await _context.SaveChangesAsync();

            return (true, "Administrador creado correctamente.");
        }

        // ─────────────────────────────────────────
        // Login — valida cedula + contraseña
        // ─────────────────────────────────────────
        public async Task<(bool Success, string Message)> LoginAsync(
            string cedula,
            string contrasena)
        {
            if (string.IsNullOrWhiteSpace(cedula) || string.IsNullOrWhiteSpace(contrasena))
                return (false, "Ingresa tu cédula y contraseña.");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Cedula == cedula.Trim());

            if (user == null)
                return (false, "Cédula o contraseña incorrectos.");

            bool passwordValida = BCrypt.Net.BCrypt.Verify(contrasena, user.Contrasena);

            if (!passwordValida)
                return (false, "Cédula o contraseña incorrectos.");

            // Actualizar LastLogin
            user.LastLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            // Guardar sesión activa
            CurrentUser = user;

            return (true, $"Bienvenido, {user.Nombre}.");
        }

        // ─────────────────────────────────────────
        // Cierra la sesión actual
        // ─────────────────────────────────────────
        public void Logout()
        {
            CurrentUser = null;
        }
    }
}