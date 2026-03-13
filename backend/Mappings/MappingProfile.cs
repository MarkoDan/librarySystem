using AutoMapper;
using backend.Models;
using backend.DTOs;

namespace backend.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // 1 Base Item mapping with polymorphic support
            CreateMap<Item, ItemDTO>()
                // This tells the frontend if the object is a "Book", "Game", etc.
                .ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => src.GetType().Name))
                .Include<Book, BookDTO>()
                .Include<Game, GameDTO>()
                .Include<Film, FilmDTO>()
                .Include<Music, MusicDTO>()
                .Include<Magazine, MagazineDTO>();

            CreateMap<Book, BookDTO>();
            CreateMap<Game, GameDTO>();
            CreateMap<Film, FilmDTO>();
            CreateMap<Music, MusicDTO>();
            CreateMap<Magazine, MagazineDTO>();

            // User Profile
            CreateMap<ApplicationUser, UserProfileDTO>();

            // Borrowed Items (links Item details to the borrow record)
            CreateMap<BorrowedItem, BorrowedItemDTO>()
                .ForMember(dest => dest.ItemTitle, opt => opt.MapFrom(src => src.Item.Title))
                .ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => src.Item.GetType().Name));

            // Wishlist
            CreateMap<WishlistItem, WishlistItemDTO>()
                .ForMember(dest => dest.ItemTitle, opt => opt.MapFrom(src => src.Item.Title))
                .ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => src.Item.GetType().Name))
                .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.Item.CoverImageUrl));


            // 2. CREATE MAPPINGS (DTO -> Model)

            CreateMap<BookCreateDTO, Book>();
            CreateMap<GameCreateDTO, Game>();
            CreateMap<FilmCreateDTO, Film>();
            CreateMap<MusicCreateDTO, Music>();
            CreateMap<MagazineCreateDTO, Magazine>();

            CreateMap<UserRegisterDTO, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));

            // Requests for relationships
            CreateMap<BorrowRequestDTO, BorrowedItem>();
            CreateMap<WishlistCreateDTO, WishlistItem>();


            // 3. UPDATE MAPPINGS (DTO -> Model)

            CreateMap<BookUpdateDTO, Book>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<GameUpdateDTO, Game>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<FilmUpdateDTO, Film>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<MusicUpdateDTO, Music>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<MagazineUpdateDTO, Magazine>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<UserUpdateDTO, ApplicationUser>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<AdminUserUpdateDTO, ApplicationUser>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}