using CrossD.Core.Auth.Entities;
using CrossD.Core.Auth.ObjectModel.Dto;
using CrossD.Core.Auth.Services;
using CrossD.Core.Base.ObjectModel.Args;
using CrossD.Core.Base.ServiceModel.Classifiers;
using CrossD.Core.Base.ServiceModel.Database;
using CrossD.Core.DependencyInjection;
using CrossD.Global.Helpers;
using CrossD.Global.ObjectModel.Args;
using CrossD.Global.ObjectModel.Dto;
using CrossD.Global.ObjectModel.Entities;
using CrossD.Global.Objects;
using CrossD.Global.Objects.UserObjects;
using CrossD.Global.ServiceModel.Classifiers;
using CrossD.Global.ServiceModel.Database;
using CrossD.Global.ServiceModel.Documents;
using CrossD.Global.ServiceModel.Menu;
using CrossD.Global.ServiceModel.Objects;
using CrossD.Global.ServiceModel.Persons;
using Microsoft.Extensions.DependencyInjection;

namespace CrossD.Global.DependencyInjection
{
    public static class GlobalDependencyInjectionExtensions
    {
        public static void AddApplication(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbApplication, int>()
                .CreateUsing<IApplication, DefaultGlobalCreator<glbApplication, IApplication>>()
                .RetrieveUsing<GlobalEntryReader<glbApplication, int>>()
                .UpdateUsing<IApplication, DefaultGlobalUpdater<glbApplication, IApplication>>()
                .QueryUsing<GlobalClassifier<glbApplication>>()
                .ReadAs<IApplication>()
                    .EntryUsing<DefaultGlobalSourceReader<glbApplication, IApplication>>();

            serviceDescriptors.AddClassifier<glbApplication, ClassifierReader<glbApplication>>();
        }
        public static void AddApplicationMenu(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glb_menu, int>()
                .CreateUsing<IApplicationMenuItem, DefaultGlobalCreator<glb_menu, IApplicationMenuItem>>()
                .RetrieveUsing<GlobalEntryReader<glb_menu, int>>()
                .UpdateUsing<IApplicationMenuItem, DefaultGlobalUpdater<glb_menu, IApplicationMenuItem>>()
                .DeleteUsing<DefaultGlobalDeleter<glb_menu>>()
                .QueryUsing<GlobalMenuQueryService>()
                .ReadAs<IMenuItem>()
                    .ListUsing<IUserApplicationArgs, DefaultArgumentReader<glb_menu, IMenuItem, IUserApplicationArgs>>()
                .ReadAs<IApplicationMenuItem>()
                    .ListUsing<IApplicationArgs, DefaultArgumentReader<glb_menu, IApplicationMenuItem, IApplicationArgs>>()
                    .EntryUsing<DefaultGlobalSourceReader<glb_menu, IApplicationMenuItem>>();
        }
        public static void AddContragents(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbContragentAll, int>()
                .RetrieveUsing<GlobalEntryReader<glbContragentAll, int>>()
                .QueryUsing<GlobalContragentQueryService>()
                .ReadAs<IContragent>()
                .EntryUsing<DefaultGlobalSourceReader<glbContragentAll, IContragent>>()
                .PageUsing<IContragentSearchArgs, ContragentReader>()
                .PageUsing<IObjectContragentSearchArgs, ContragentReader>();
            serviceDescriptors.UseTable<glbObjectContragent, int>()
                .QueryUsing<ObjectContragentQueryService>()
                .ReadAs<IObjectContragent>()
                .EntryUsing<DefaultGlobalSourceReader<glbObjectContragent, IObjectContragent>>()
                .ListUsing<glbContragentAll, ObjectContragentReader>();
        }
        public static void AddGlobalUsers(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<CrossDUser, int>()
                .QueryUsing<UserObjectQueryService>()
                .ReadAs<IUserInfo>()
                .PageUsing<IObjectUserArgs, ObjectDetailPageReader<CrossDUser, IUserInfo, IObjectUserArgs>>();
        }
        public static void AddFaq(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbFAQ, int>()
                .CreateUsing<IQuestion, DefaultGlobalCreator<glbFAQ, IQuestion>>()
                .RetrieveUsing<GlobalEntryReader<glbFAQ, int>>()
                .UpdateUsing<IQuestion, DefaultGlobalUpdater<glbFAQ, IQuestion>>()
                .DeleteUsing<DefaultGlobalDeleter<glbFAQ>>()
                .QueryUsing<AnswerQueryService>()
                .ReadAs<IQuestion>()
                .EntryUsing<DefaultGlobalSourceReader<glbFAQ, IQuestion>>()
                .PageUsing<IQuestionArgs, PageReaderAsync<glbFAQ, IQuestion, IQuestionArgs>>();
        }
        public static void AddNews(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbNews, int>()
                .CreateUsing<INewsHeadline, DefaultGlobalCreator<glbNews, INewsHeadline>>()
                .RetrieveUsing<GlobalEntryReader<glbNews, int>>()
                .QueryUsing<NewsQueryService>()
                .ReadAs<INewsHeadline>()
                .EntryUsing<DefaultGlobalSourceReader<glbNews, INewsHeadline>>()
                .PageUsing<INewsArgs, PageReaderAsync<glbNews, INewsHeadline, INewsArgs>>();
        }
        public static void AddLicenses(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbLicense, int>()
                .CreateUsing<ILicense, DefaultGlobalCreator<glbLicense, ILicense>>()
                .RetrieveUsing<GlobalEntryReader<glbLicense, int>>()
                .QueryUsing<LicenseQueryService>()
                .ReadAs<ILicense>()
                .EntryUsing<DefaultGlobalSourceReader<glbLicense, ILicense>>()
                .PageUsing<ILicenseSearchArgs, ObjectDetailPageReader<glbLicense, ILicense, ILicenseSearchArgs>>();
            serviceDescriptors.UseTable<glbLicenseType, int>()
                .RetrieveUsing<GlobalEntryReader<glbLicenseType, int>>()
                .QueryUsing<GlobalClassifier<glbLicenseType>>()
                .ReadAs<ILicenseType>()
                .EntryUsing<DefaultGlobalSourceReader<glbLicenseType, ILicenseType>>();
            serviceDescriptors.AddClassifier<glbLicenseType, ClassifierReader<glbLicenseType>>();
        }
        public static void AddObjects(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbObjectGroup, int>()
                .RetrieveUsing<GlobalEntryReader<glbObjectGroup, int>>()
                .QueryUsing<ObjectGroupReader>()
                .ReadAs<IObjectGroup>()
                .EntryUsing<DefaultGlobalSourceReader<glbObjectGroup, IObjectGroup>>();
            serviceDescriptors.UseTable<glbObjectType, int>()
                .RetrieveUsing<GlobalEntryReader<glbObjectType, int>>()
                .QueryUsing<ObjectTypeReader>()
                .ReadAs<IObjectType>()
                .EntryUsing<DefaultGlobalSourceReader<glbObjectType, IObjectType>>();
            serviceDescriptors.UseTable<glbObjectStatus, int>()
                .RetrieveUsing<GlobalEntryReader<glbObjectStatus, int>>()
                .QueryUsing<GlobalClassifier<glbObjectStatus>>()
                .ReadAs<IObjectStatus>()
                .EntryUsing<DefaultGlobalSourceReader<glbObjectStatus, IObjectStatus>>();
            serviceDescriptors.AddClassifier<glbObjectGroup, ClassifierReader<glbObjectGroup>>();
            serviceDescriptors.AddClassifier<glbObjectType, ClassifierReader<glbObjectType>>();
            serviceDescriptors.AddClassifier<glbObjectStatus,  ClassifierReader<glbObjectStatus>>();

            serviceDescriptors.UseTable<glbObject, int>()
                .RetrieveUsing<GlobalEntryReader<glbObject, int>>()
                .QueryUsing<ObjectQueryService>()
                .ReadAs<IObjectRecord>()
                    .EntryUsing<DefaultGlobalSourceReader<glbObject, IObjectRecord>>()
                    .PageUsing<IObjectSearchArgs, PageReaderAsync<glbObject, IObjectRecord, IObjectSearchArgs>>();
            serviceDescriptors.UseTable<glbUserObject, int>()
                .QueryUsing<UserObjectQueryService>()
                .ReadAs<IObjectRecord>()
                .ListUsing<CrossDUser, DefaultArgumentReader<glbUserObject, IObjectRecord, CrossDUser>>();
        }
        public static void AddResponsibles(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glb_responsible_area, int>()
                .CreateUsing<IResponsibleArea, DefaultGlobalCreator<glb_responsible_area, IResponsibleArea>>()
                .RetrieveUsing<GlobalEntryReader<glb_responsible_area, int>>()
                .QueryUsing<ResponsibleAreaQueryService>()
                .ReadAs<IResponsibleArea>()
                .EntryUsing<DefaultGlobalSourceReader<glb_responsible_area, IResponsibleArea>>()
                .PageUsing<IResponsibleAreaSearchArgs, PageReaderAsync<glb_responsible_area, IResponsibleArea, IResponsibleAreaSearchArgs>>()
                .ReadAs<IResponsibleAreaInfo>()
                .PageUsing<IResponsibleAreaSearchArgs, ResponsibleInfoPageReader>();
            serviceDescriptors.UseTable<glb_responsible_area_object, int>()
                .QueryUsing<ObjectResponsibleAreaQueryService>()
                .ReadAs<IResponsibleAreaObject>()
                .PageUsing<IResponsibleAreaSearchArgs, ObjectDetailPageReader<glb_responsible_area_object, IResponsibleAreaObject, IResponsibleAreaSearchArgs>>();
            serviceDescriptors.UseTable<glb_object_division, int>()
                .CreateUsing<IObjectDivision, DefaultGlobalCreator<glb_object_division, IObjectDivision>>()
                .RetrieveUsing<GlobalEntryReader<glb_object_division, int>>()
                .QueryUsing<ObjectDivisionQueryService>()
                .ReadAs<IObjectDivision>()
                .EntryUsing<DefaultGlobalSourceReader<glb_object_division, IObjectDivision>>()
                .PageUsing<IDivisionSearchArgs, ObjectDetailPageReader<glb_object_division, IObjectDivision, IDivisionSearchArgs>>();
            serviceDescriptors.UseTable<glb_person_responsible, long>()
                .RetrieveUsing<GlobalEntryReader<glb_person_responsible, long>>()
                .QueryUsing<PersonResponsibleQueryService>()
                .ReadAs<IPersonResponsibleBase>()
                .EntryUsing<DefaultGlobalSourceReader<glb_person_responsible, IPersonResponsibleBase>>()
                .ReadAs<IPersonResponsibleFull>()
                .EntryUsing<DefaultGlobalSourceReader<glb_person_responsible, IPersonResponsibleFull>>()
                .PageUsing<IResponsibleSearchArgs, ObjectDetailPageReader<glb_person_responsible, IPersonResponsibleFull, IResponsibleSearchArgs>>()
                .ConsumeSearch<IResponsiblePersonPosition>()
                .Using<IPersonPositionSearchArgs, DefaultConsumerSearcher<glb_person_responsible, IResponsiblePersonPosition, IPersonPositionSearchArgs>>();
        }
        public static void AddCountries(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbCountry, int>()
                .CreateUsing<ICountry, DefaultGlobalCreator<glbCountry, ICountry>>()
                .RetrieveUsing<GlobalEntryReader<glbCountry, int>>()
                .QueryUsing<CountryQueryService>()
                .ReadAs<ICountry>()
                .EntryUsing<DefaultGlobalSourceReader<glbCountry, ICountry>>()
                .PageUsing<ISearch, PageReaderAsync<glbCountry, ICountry, ISearch>>();
        }
        public static void AddCities(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbCity, int>()
                .CreateUsing<ICity, DefaultGlobalCreator<glbCity, ICity>>()
                .RetrieveUsing<GlobalEntryReader<glbCity, int>>()
                .QueryUsing<GlobalClassifier<glbCity>>()
                .ReadAs<ICity>()
                .EntryUsing<DefaultGlobalSourceReader<glbCity, ICity>>();
            serviceDescriptors.AddClassifier<glbCity, ClassifierReader<glbCity>>();
        }
        public static void AddCommission(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbCommission, long>()
                .CreateUsing<ICommission, DefaultGlobalCreator<glbCommission, ICommission>>()
                .RetrieveUsing<GlobalEntryReader<glbCommission, long>>()
                .UpdateUsing<ICommission, DefaultGlobalUpdater<glbCommission, ICommission>>()
                .DeleteUsing<DefaultGlobalDeleter<glbCommission>>()
                .QueryUsing<CommissionQueryService>()
                .ConsumeSearch<IPersonPositionFull>()
                .Using<IPersonPositionSearchArgs, CommissionPersonPositionSearcher>()
                .ReadAs<ICommission>()
                .EntryUsing<DefaultGlobalSourceReader<glbCommission, ICommission>>()
                .PageUsing<ICommissionSearchArgs, ObjectDetailPageReader<glbCommission, ICommission, ICommissionSearchArgs>>()
                .ContainerUsing<ICommissionContainer>()
                .DetailsUsing<CommissionContainerReader>();

            serviceDescriptors.UseTable<glbCommissionDetail, long>()
                .RetrieveUsing<GlobalEntryReader<glbCommissionDetail, long>>()
                .QueryUsing<CommissionDetailQueryService>()
                .ReadAs<ICommissionDetail>()
                .EntryUsing<CommissionDetailReader>()
                .ListUsing<glbCommission, CommissionDetailReader>()
                .ConsumeSearch<IPersonPositionFull>()
                .Using<IPersonPositionSearchArgs, DefaultConsumerSearcher<glbCommissionDetail, IPersonPositionFull, IPersonPositionSearchArgs>>();
        }
        public static void AddPersonal(this IServiceCollection serviceDescriptors)
        {
            serviceDescriptors.UseTable<glbPosition, int>()
                .CreateUsing<IPosition, DefaultGlobalCreator<glbPosition, IPosition>>()
                .RetrieveUsing<GlobalEntryReader<glbPosition, int>>()
                .QueryUsing<PositionQueryService>()
                .ReadAs<IPosition>()
                .EntryUsing<DefaultGlobalSourceReader<glbPosition, IPosition>>()
                .PageUsing<ISearch, PageReaderAsync<glbPosition, IPosition, ISearch>>();
            serviceDescriptors.UseTable<glbPerson, long>()
                .CreateUsing<IPerson, DefaultGlobalCreator<glbPerson, IPerson>>()
                .RetrieveUsing<GlobalEntryReader<glbPerson, long>>()
                .QueryUsing<PersonQueryService>()
                .ReadAs<IPerson>()
                .EntryUsing<DefaultGlobalSourceReader<glbPerson, IPerson>>()
                .PageUsing<IPersonSearchArgs, ObjectDetailPageReader<glbPerson, IPerson, IPersonSearchArgs>>()
                .ReadAs<IPersonInfo>()
                .PageUsing<IPersonPositionSearchArgs, PersonInfoReader>();
            serviceDescriptors.UseTable<glb_person_position, long>()
                .RetrieveUsing<GlobalEntryReader<glb_person_position, long>>()
                .QueryUsing<PersonPositionQueryService>()
                .ReadAs<IPersonPosition>()
                .EntryUsing<DefaultGlobalSourceReader<glb_person_position, IPersonPosition>>()
                .ReadAs<IPersonPositionFull>()
                .EntryUsing<DefaultGlobalSourceReader<glb_person_position, IPersonPositionFull>>()
                .PageUsing<IPersonPositionSearchArgs, ObjectDetailPageReader<glb_person_position, IPersonPositionFull, IPersonPositionSearchArgs>>();
        }
    }
}
