using GymAccessBackend.Core.Interfaces;
using GymAccessBackend.WebAPI.Request;
using GymAccessBackend.WebAPI.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GymAccessBackend.WebAPI.Controllers
{
    [ApiController]
    [Route("reservations")]
    public class ReservationsController : ControllerBase
    {
        private readonly IPurchaseLogic _purchaseLogic;
        private readonly IReservationRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public ReservationsController(IPurchaseLogic purchaseLogic, IReservationRepository repository, IWebHostEnvironment environment)
        {
            _purchaseLogic = purchaseLogic;
            _repository = repository;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Debug listing; hidden outside Development.
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            var reservations = await _repository.GetAllReservationsAsync();
            return Ok(reservations.Select(r => new
            {
                r.Id,
                r.CardHolder,
                CardNumber = r.CardNumber is { Length: > 4 } ? new string('*', r.CardNumber.Length - 4) + r.CardNumber[^4..] : r.CardNumber,
                r.Email,
                r.DayRequested,
                Status = r.Status.ToString(),
                r.EmailSent,
                HasQrCode = !string.IsNullOrEmpty(r.QrCodeToken),
                r.CreatedAt,
                r.UpdatedAt
            }));
        }

        [HttpPost]
        public async Task<IActionResult> Create(PurchaseRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CardNumber) ||
                string.IsNullOrWhiteSpace(request.CardHolder) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                request.DayRequested == null)
            {
                return BadRequest("Invalid reservation request.");
            }

            var dayRequested = request.DayRequested.GetValueOrDefault();
            var result = await _purchaseLogic.ProcessPurchaseAsync(
                request.CardNumber,
                request.CardHolder,
                request.Email,
                dayRequested);

            if (!result.IsSuccess)
            {
                return Problem(detail: result.ErrorMessage, statusCode: StatusCodes.Status500InternalServerError);
            }

            return Ok(new PurchaseResponse
            {
                Email = request.Email,
                DayRequested = dayRequested,
                QrCodeToken = result.QrCode
            });
        }
    }
}
