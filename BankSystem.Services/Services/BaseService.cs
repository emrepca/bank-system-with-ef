using BankSystem.EF.Entities;

namespace BankSystem.Services.Services
{
    public abstract class BaseService : IDisposable
    {
#pragma warning disable CA1051 // Do not declare visible instance fields
        protected readonly BankContext _context;
#pragma warning restore CA1051 // Do not declare visible instance fields
        private bool _disposed;

        protected BaseService(BankContext context)
        {
            this._context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    this._context?.Dispose();
                }
                this._disposed = true;
            }
        }

    }
}
