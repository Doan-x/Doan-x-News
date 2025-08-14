using AutoMapper;
using ReadNewsAPI.DTOs.Request;
using ReadNewsAPI.DTOs.Response;
using ReadNewsAPI.Models;

namespace ReadNewsAPI.AutoMapper;

public class ProfileMapping: Profile
{
    public ProfileMapping()
    {
        // Request
        CreateMap<RegisterDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password));
        CreateMap<CategoryRequest, Category>();
        CreateMap<ArticleRequest, Article>()
             .ForMember(dest => dest.Tags,
                opt => opt.MapFrom(src => src.Tags != null
                    ? src.Tags.Select(tagName => new Tag { Name = tagName }).ToList()
                    : new List<Tag>()));

        // Response
        CreateMap<Tag, TagResponse>();
        CreateMap<User, AuthorResponse>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.UserId));
        CreateMap<Category, CategoryResponse>();

        CreateMap<Article, ArticleResponse>()
            .ForMember(dest => dest.TagResponses,
                opt => opt.MapFrom(src => src.Tags))
            .ForMember(dest => dest.ArticleId, opt=> opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.TotalComments, opt=> opt.MapFrom(src=> src.Comments.Count));
        CreateMap<Comment, CommentResponse>();
        CreateMap<ArticleContent, ArticleContentResponse>();

        CreateMap<Article, ArticleDetailResponse>()
            .ForMember(dest => dest.TagResponses,
                opt => opt.MapFrom(src => src.Tags != null
                    ? src.Tags.ToList()
                    : new List<Tag>()))
            .ForMember(dest => dest.Content,
                opt => opt.MapFrom(src => src.ArticleContent))
            .ForMember(dest => dest.ArticleId, opt => opt.MapFrom(src => src.Id));
    }   
}
