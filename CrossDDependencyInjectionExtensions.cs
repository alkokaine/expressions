using CrossD.Core.Base.Documents.Dto;
using CrossD.Core.Base.Interfaces;
using CrossD.Core.Base.ObjectModel.Common;
using CrossD.Core.Base.ServiceModel.Classifiers;
using CrossD.Core.Base.ServiceModel.Database;
using CrossD.Core.Base.ServiceModel.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Core.DependencyInjection
{
    public static class CrossDDependencyInjectionExtensions
    {
        public static IEntityRegistrationExpression<TEntity> UseTable<TEntity, TKey>(this IServiceCollection serviceDescriptors) where TEntity : class 
        {
            return new RegistrationExpression(serviceDescriptors).UseEntry<TEntity, TKey>();
        }

        public static IServiceCollection AddPostgres<TContext>(this IServiceCollection services, string connection)
            where TContext: DbContext
        {
            services.AddSingleton<DbContextFactory<TContext>>();
            services.AddDbContextFactory<TContext>(options => options.UseNpgsql(connection), ServiceLifetime.Singleton);
            return services;
        }
        
        public static IServiceCollection AddKeyReader<TSource, TKey, TReader>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TReader : class, IAsyncKeyReader<TSource, TKey>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IAsyncKeyReader<TSource, TKey>), typeof(TReader), lifetime));
            return services;
        }

        public static IServiceCollection AddDeleter<TSource, TDeleter>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TDeleter : class, IDbDeleter<TSource>
            where TSource : class
        {
            services.Add(ServiceDescriptor.Describe(typeof(IDbDeleter<TSource>), typeof(TDeleter), lifetime));
            return services;
        }

        public static IServiceCollection AddUpdater<TSource, TResult, TUpdater>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TUpdater : class, IDbUpdater<TSource, TResult>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IDbUpdater<TSource, TResult>), typeof(TUpdater), lifetime));
            return services;
        }

        public static IServiceCollection AddCreator<TSource, TResult, TCreator>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TCreator : class, IDbCreator<TSource, TResult>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IDbCreator<TSource, TResult>), typeof(TCreator), lifetime));
            return services;
        }

        public static IServiceCollection AddSourceReader<TSource, TResult, TReader>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TReader : class, IReadBySource<TResult, TSource>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IReadBySource<TResult, TSource>), typeof(TReader), lifetime));
            return services;
        }
        public static IServiceCollection AddPageReader<TResult, TArgs, TReader>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TReader : class, IPageReaderAsync<TResult, TArgs>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IPageReaderAsync<TResult, TArgs>), typeof(TReader), lifetime));
            return services;
        }

        public static IServiceCollection AddDefaultPageReader<TSource, TResult, TArgs>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TSource : class
            where TResult : IRecord<TSource>
        {
            services.AddPageReader<TResult, TArgs, PageReaderAsync<TSource, TResult, TArgs>>(lifetime);
            return services;
        }

        public static IServiceCollection AddQueryReader<TSource, TArgs, TQueryReader>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TQueryReader : class, IQueryReader<TSource, TArgs>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IQueryReader<TSource, TArgs>), typeof(TQueryReader), lifetime));
            return services;
        }

        public static IServiceCollection AddRecordReader<TSource, TRecordQuery>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TRecordQuery : class, IQueryWhereRecord<TSource>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IQueryWhereRecord<TSource>), typeof(TRecordQuery), lifetime));
            return services;
        }

        public static IServiceCollection AddOwnerQuery<TDetail, TOwner, TOwnerQuery>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TOwnerQuery : class, IQueryWhereOwner<TDetail, TOwner>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IQueryWhereOwner<TDetail, TOwner>), typeof(TOwnerQuery), lifetime));
            return services;
        }

        public static IServiceCollection AddOwnerQuery<TDetail, TOwner, TArgs, TOwnerQuery>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
        {
            services.Add(ServiceDescriptor.Describe(typeof(IQueryWhereOwner<TDetail, TOwner, TArgs>), typeof(TOwnerQuery), lifetime));
            return services;
        }

        public static IServiceCollection AddArgumentQuery<TSource, TArgs, TQuery>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TQuery: class, IQueryWhere<TSource, TArgs>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IQueryWhere<TSource, TArgs>), typeof(TQuery), lifetime));
            return services;
        }

        public static IServiceCollection AddWhereInQuery<TSource, TArgs, TQuery>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TQuery: IQueryWhereIn<TSource, TArgs>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IQueryWhereIn<TSource, TArgs>), typeof(TQuery), lifetime));
            return services;
        }

        public static IServiceCollection AddArgumentReader<TResult, TArgs, TReader>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TReader: class, IReaderAsync<TResult, TArgs>, IReadArgsAsync<TResult, TArgs>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IReaderAsync<TResult, TArgs>), typeof(TReader), lifetime));
            services.Add(ServiceDescriptor.Describe(typeof(IReadArgsAsync<TResult, TArgs>), typeof(TReader), lifetime));
            return services;
        }

        public static IServiceCollection AddQueryWhere<TSource, TArgs, TQuery>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TQuery: class, IQueryWhere<TSource, TArgs>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IQueryWhere<TSource, TArgs>), typeof(TQuery), lifetime));
            return services;
        }

        public static IServiceCollection AddDefaultArgumentReader<TSource, TResult, TArgs>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
        {
            services.AddArgumentReader<TResult, TArgs, DefaultArgumentReader<TSource, TResult, TArgs>>(lifetime);
            return services;
        }

        public static IServiceCollection AddClassifier<TSource, TClassifier>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TClassifier: class, IClassifierReaderAsync<TSource>
            where TSource: class
        {
            services.Add(ServiceDescriptor.Describe(typeof(IClassifierReaderAsync<TSource>), typeof(TClassifier), lifetime));
            return services;
        }

        public static IServiceCollection AddClassifier<TSource>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TSource: class
        {
            services.AddClassifier<TSource, ClassifierReader<TSource>>(lifetime);
            return services;
        }

        public static IServiceCollection AddDetailReader<TSource, TResult, TReader>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TResult: IDetailContainer
            where TReader: class, IDetailsAsync<TResult, TSource>
        {
            services.Add(ServiceDescriptor.Describe(typeof(IDetailsAsync<TResult, TSource>), typeof(TReader), lifetime));
            return services;
        }

        public static IServiceCollection AddDefaultContainerReader<TSource, TResult>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TResult: IDetailContainer
        {
            services.Add(ServiceDescriptor.Describe(typeof(IDetailsAsync<TResult, TSource>), typeof(DefaultDetailContainerReader<TResult, TSource>), lifetime));
            return services;
        }

        public static IServiceCollection AddConsumerSearcher<TConsumer, TResult, TArgs, TSearcher>(this IServiceCollection serviceDescriptors,  ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TSearcher: class, ISearchAsync<TConsumer, TResult, TArgs>
            where TResult: ISuggestion
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(ISearchAsync<TConsumer, TResult, TArgs>), typeof(TSearcher), lifetime)); 
            return serviceDescriptors;
        }

        public static IServiceCollection AddDefaultConsumerSearcher<TConsumar, TResult>(this IServiceCollection serviceDescriptors, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TResult: ISuggestion
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(ISearchAsync<TConsumar, TResult, TConsumar>), typeof(DefaultConsumerSearcher<TConsumar, TResult, TConsumar>), lifetime));
            return serviceDescriptors;
        }

        public static IServiceCollection AddDefaultConsumerSearcher<TConsumer, TResult, TArgs>(this IServiceCollection serviceDescriptors, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TResult: ISuggestion
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(ISearchAsync<TConsumer, TResult, TArgs>), typeof(DefaultConsumerSearcher<TConsumer, TResult, TArgs>), lifetime));
            return serviceDescriptors;
        }

        public static IServiceCollection AddArgumentSearcher<TResult, TArgs, TSearcher>(this IServiceCollection serviceDescriptors, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TResult: ISuggestion
            where TSearcher: class, ISearchAsync<TResult, TArgs>
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(ISearchAsync<TResult, TArgs>), typeof(TSearcher), lifetime));
            return serviceDescriptors;
        }

        public static IServiceCollection AddDefaultArgumentSearcher<TSource, TResult, TArgs>(this IServiceCollection serviceDescriptors, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TSource : class
            where TResult: ISuggestion
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(ISearchAsync<TResult, TArgs>), typeof(DefaultArgumentSearcher<TSource, TResult, TArgs>), lifetime));
            return serviceDescriptors;
        }

        public static IServiceCollection AddSearcher<TResult, TArgs, TSearcher>(this IServiceCollection serviceDescriptors, ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TSearcher: class, ISearchAsync<TResult, TArgs>
            where TResult: ISuggestion
        {
            serviceDescriptors.Add(ServiceDescriptor.Describe(typeof(ISearchAsync<TResult, TArgs>), typeof(TSearcher), lifetime));
            return serviceDescriptors;
        }
    }
}
