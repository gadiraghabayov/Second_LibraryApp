using AutoMapper;
using LibraryApp.Domain.Entities.AuthorEntity;
using LibraryApp.Domain.Entities.BookCopyEntity;
using LibraryApp.Domain.Entities.BookEntity;
using LibraryApp.Domain.Entities.CategoryEntity;
using LibraryApp.Domain.Entities.FineEntity;
using LibraryApp.Domain.Entities.LoanEntity;
using LibraryApp.Domain.Entities.PublisherEntity;
using LibraryApp.Domain.Entities.ReservationEntity;
using LibraryApp.Domain.Entities.ReviewEntity;
using LibraryApp.Domain.Entities.UserEntity;

namespace LibraryApp.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()  
        {

            // Author
            CreateMap<Author, AuthorDto>();
            CreateMap<CreateAuthorDto, Author>();
            CreateMap<UpdateAuthorDto, Author>();

            // Category
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            // Publisher
            CreateMap<Publisher, PublisherDto>();
            CreateMap<CreatePublisherDto, Publisher>();
            CreateMap<UpdatePublisherDto, Publisher>();

            // BookCopy
            CreateMap<BookCopy, BookCopyDto>();
            CreateMap<CreateBookCopyDto, BookCopy>();
            CreateMap<UpdateBookCopyDto, BookCopy>();

            // Review
            CreateMap<Review, ReviewDto>();
            CreateMap<CreateReviewDto, Review>();
            CreateMap<UpdateReviewDto, Review>();

            // Loan
            CreateMap<Loan, LoanDto>();
            CreateMap<CreateLoanDto, Loan>();
            CreateMap<UpdateLoanDto, Loan>();

            // Fine
            CreateMap<Fine, FineDto>();
            CreateMap<CreateFineDto, Fine>();
            CreateMap<UpdateFineDto, Fine>();

            // Reservation
            CreateMap<Reservation, ReservationDto>();
            CreateMap<CreateReservationDto, Reservation>();
            CreateMap<UpdateReservationDto, Reservation>();

            // User
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>();

            // Book
            CreateMap<Book, BookDto>();
            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();
        }
    }
}

