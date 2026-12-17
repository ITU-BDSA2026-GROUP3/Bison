using Bison.infrastructure.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Bison.Core.domain_model;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;


namespace Bison.Razor.Pages;

public class UserTimelineModel : PageModel
{
    private const int PageSize = 32;
    private readonly IObservationService _observationService;
    private readonly IAuthorService _authorService;
    private readonly IDetailsService _detailsService;
    private readonly ITaxonomyService _taxonomyService;

    public List<ObservationDto> Observations { get; private set; } = new();
    public List<CommentDto> Comments { get; private set; } = new();
    public List<ProposalDto> Proposals { get; private set; } = new();

    [BindProperty]
    public IFormFile? IMAGE { get; set; }

    [BindProperty]
    public String? LICENCE { get; set;}

    [BindProperty]
        public List<SelectListItem> Licences { get; } = new List<SelectListItem>
        {
            new() { Value = "CC BY", Text = "CC BY" },
            new() { Value = "CC BY-SA", Text = "CC BY-SA" },
            new() { Value = "CC BY-ND", Text = "CC BY-ND" },
            new() { Value = "CC BY-NC", Text = "CC BY-NC" },
            new() { Value = "CC BY-NC-SA", Text = "CC BY-NC-SA" },
            new() { Value = "CC BY-NC-ND", Text = "CC BY-NC-ND" }
        };

    public UserTimelineModel(IObservationService observationService, IAuthorService authorService, IDetailsService detailsService, ITaxonomyService taxonomyService)
    {
        _observationService = observationService;
        _authorService = authorService;
        _detailsService = detailsService;
        _taxonomyService = taxonomyService;
    }

    public async Task<IActionResult> OnPostCreateAsync(
        [FromRoute] string authorId)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Challenge();
        }

        if(currentUserId != authorId)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            await LoadPageDataAsync(authorId, 1);
            return Page();
        }

        var taxons = await _taxonomyService.GetTaxons();

        if(!NewObservationTaxonId.HasValue || !taxons.Any(t => t.Id == NewObservationTaxonId.Value))
        {
            ModelState.AddModelError(nameof(NewObservationTaxonId),"Please select as valid animal.");

            await LoadPageDataAsync(authorId,1);
            return Page();
        }
        if (IMAGE != null) {
            try {
                using var img = Image.Load(IMAGE.OpenReadStream());
                using var ms = new MemoryStream();
                if (img.Height > 720) img.Mutate(x => x.Resize(img.Width, 720));
                if (img.Width > 668) img.Mutate(x => x.Resize(668, img.Height));
                await img.SaveAsJpegAsync(ms);
                Byte[] bytes = ms.ToArray();
                await _observationService.CreateObservation(NewObservationText,currentUserId,NewObservationTaxonId.Value, bytes, LICENCE);
                return RedirectToPage("/Public");
            }
            catch
            {
                return BadRequest("File is not a valid image.");
            }
        }

        await _observationService.CreateObservation(NewObservationText,currentUserId,NewObservationTaxonId.Value);

        return RedirectToPage("/UserTimeline", new {authorId = currentUserId});
    }

    public AuthorDto? author
    {
        get; private set;
    }

    public int CurrentPage { get; private set; } = 1;

    public bool HasPreviousPage => CurrentPage > 1;

    public bool HasNextPage => Observations.Count == PageSize;

    [BindProperty]
    [Required(ErrorMessage = "Please enter an observation.")]
    public string NewObservationText{get; set;} = string.Empty;

    [BindProperty]
    [Required(ErrorMessage ="Please select an animal.")]
    public int? NewObservationTaxonId{get; set;}

    public SelectList TaxonDropDown{get; private set;}
    = new SelectList(new List <Taxon>(), "Id", "Name");

    public async Task<ActionResult> OnGetAsync([FromRoute] string authorId, [FromQuery] int page = 1)
    {
    
        await LoadPageDataAsync(authorId, page);

        return Page();
    }

    private async Task LoadPageDataAsync(string authorId, int page)
    {
        try
        {
            author = await _authorService.GetAuthor(authorId);
        }
        catch
        {

        }

        CurrentPage = Math.Max(page,1);

        if(author != null)
        {
            Observations = await _observationService.GetObservationsFromAuthor(authorId, CurrentPage);
            Comments = await _detailsService.GetCommentsFromAuthor(authorId);
            Proposals = await _detailsService.GetProposalsFromAuthor(authorId);
        }

        var taxons = await _taxonomyService.GetTaxons();

        TaxonDropDown = new SelectList(taxons, "Id","Name", NewObservationTaxonId);
    }
    
}