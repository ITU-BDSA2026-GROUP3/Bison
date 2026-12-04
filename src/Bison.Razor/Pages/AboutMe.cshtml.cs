using Bison.Core.domain_model;
using Bison.infrastructure.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Bison.Razor.Pages;

[Authorize]
public class AboutMeModel: PageModel
{
    private readonly IObservationService _observationService;
    private readonly IAuthorService _authorService;
    private readonly IDetailsService _detailsService;
    private readonly SignInManager<Author> _signInManager;

    public AuthorDto? CurrentAuthor {get; private set;}

    public List<ObservationDto> Observations{get; private set;} = new();

    public List<CommentDto> Comments {get; private set;} = new();

    public List<ProposalDto> Proposals {get; private set;} = new();

    public AboutMeModel(IObservationService observationService, IAuthorService authorService, IDetailsService detailsService, SignInManager<Author> signInManager)    {
        _observationService = observationService;
        _authorService = authorService;
        _detailsService = detailsService;
        _signInManager = signInManager;
    } 

    public async Task<IActionResult> OnGetAsync()
    {
        //Get the ID of the current user
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        
        Observations = await _observationService.GetObservationsFromAuthor(userId, 0);
        CurrentAuthor = await _authorService.GetAuthor(userId);
        Comments = await _detailsService.GetCommentsFromAuthor(userId);
        Proposals = await _detailsService.GetProposalsFromAuthor(userId);
        

        return Page();

    }
    public async Task<IActionResult> OnPostForgetMeAsync(
        bool keepObservations)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        await _authorService.ForgetUser(
            userId,
            keepObservations);

        await _signInManager.SignOutAsync();

        return RedirectToPage("/Public");
    }
}