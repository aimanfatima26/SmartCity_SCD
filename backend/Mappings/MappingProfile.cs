using AutoMapper;
using SmartCity.API.DTOs;
using SmartCity.API.Models;

namespace SmartCity.API.Mappings;

/// <summary>
/// Defines the AutoMapper configuration for the application.
/// This class handles the automated transformation between Database Entities (Models) 
/// and Data Transfer Objects (DTOs) used by the API.
/// </summary>
public class MappingProfile : Profile
{
    /// <summary>
    /// Initializes the mapping rules for various object types in the system.
    /// </summary>
    public MappingProfile()
    {
        // ── User Mappings ──────────────────────────────────────────────────
        
        // Map database User entity to a clean DTO for API responses
        CreateMap<ApplicationUser, UserDto>();
        
        // Map Admin's create-user request to the database model
        CreateMap<CreateUserRequest, ApplicationUser>()
            // Password hashing is complex logic handled in the service, so we ignore it during simple mapping
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); 

        // Map public sign-up data to the User database model
        CreateMap<SignupRequest, ApplicationUser>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

        // ── Issue Mappings ─────────────────────────────────────────────────
        
        // Map reported city issues to DTOs for dashboard and list views
        CreateMap<Issue, IssueDto>();
        
        // Map a new issue report request to the database model
        CreateIssueRequest requestMapping = null; // Placeholder for logic context
        CreateMap<CreateIssueRequest, Issue>();
        
        // Map updates to existing issues
        CreateMap<UpdateIssueRequest, Issue>()
            // Crucial: Only map fields that are NOT NULL in the request (Patch-like behavior)
            .ForAllMembers(opts =>
                opts.Condition((src, dest, srcMember) => srcMember != null));

        // ── System Setting Mappings ────────────────────────────────────────
        
        // Map internal configuration records to settings DTOs
        CreateMap<SystemSetting, SettingDto>();
    }
}
