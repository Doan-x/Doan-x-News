namespace ReadNewsAPI.Services.Implemention
{
    public class GenericInterfaceService<TEntity, TKey> : IGenericService<TEntity, TKey>
        where TEntity : class
    {
        protected readonly IGenericRepository<TEntity, TKey> _repository;

        public GenericInterfaceService(IGenericRepository<TEntity, TKey> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TKey id)
        {
            return await _repository.FindByIdAsync(id);
        }

        public async Task AddAsync(TEntity entity)
        {
            var result = await _repository.CreateAsync(entity);

            if (result == true)
            {
                await _repository.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Failed to create entity.");

            }
        }

        public async Task UpdateAsync(TEntity entity)
        {
            //if (!_repository.UpdateAsync(entity))
            //{
            //    throw new Exception("Failed to update entity.");
            //}
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(TKey id)
        {
            if(await _repository.FindByIdAsync(id) is TEntity entity)
            {
                var result = await _repository.DeleteAsync(entity);
                if (!result)
                {
                    throw new Exception("Failed to delete entity.");
                }
                await _repository.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Entity not found.");
            }
        }

    }

}
