using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Dtos;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.ParcoursUseCases.Update;
using UniversiteDomain.UseCases.ParcoursUseCases.Delete;
using UniversiteDomain.UseCases.ParcoursUseCases.Get;
using UniversiteDomain.UseCases.SecurityUseCases;
using UniversiteDomain.UseCases.SecurityUseCases.Get;

namespace UniversiteRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParcoursApiController(IRepositoryFactory repositoryFactory) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ParcoursDto>>> GetAsync()
        {
            string role="";
            string email="";
            IUniversiteUser user=null;
            try
            {
                CheckSecu(out role, out email, out user);
            }
            catch (Exception e)
            {
                return Unauthorized();
            }
            
            var uc = new GetParcoursUseCase(repositoryFactory);
            if (!uc.IsAuthorized(role)) return Unauthorized();
            try
            {
                var parcours = await uc.ExecuteAsync();
                return ParcoursDto.ToDtos(parcours);
            }
            catch (Exception e)
            {
                return ValidationProblem();
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ParcoursDto>> GetUnParcours(long id)
        {
            string role="";
            string email="";
            IUniversiteUser user=null;
            try
            {
                CheckSecu(out role, out email, out user);
            }
            catch (Exception e)
            {
                return Unauthorized();
            }
            
            var uc = new GetParcoursUseCase(repositoryFactory);
            if (!uc.IsAuthorized(role)) return Unauthorized();
            try
            {
                var parcours = await uc.ExecuteAsync(id);
                if (parcours == null) return NotFound();
                return new ParcoursDto().ToDto(parcours);
            }
            catch (Exception e)
            {
                return ValidationProblem();
            }
        }

        [HttpPost]
        public async Task<ActionResult<ParcoursDto>> PostAsync([FromBody] ParcoursDto parcoursDto)
        {
            var createParcoursUc = new CreateParcoursUseCase(repositoryFactory);
            string role="";
            string email="";
            IUniversiteUser user=null;
            try
            {
                CheckSecu(out role, out email, out user);
            }
            catch (Exception e)
            {
                return Unauthorized();
            }
            
            if (!createParcoursUc.IsAuthorized(role)) return Unauthorized();
            try
            {
                var parcours = await createParcoursUc.ExecuteAsync(parcoursDto.ToEntity());
                var dto = new ParcoursDto().ToDto(parcours);
                return CreatedAtAction(nameof(GetUnParcours), new { id = dto.Id }, dto);
            }
            catch (Exception e)
            {
                return ValidationProblem();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ParcoursDto>> PutAsync(long id, [FromBody] ParcoursDto parcoursDto)
        {
            var updateParcoursUc = new UpdateParcoursUseCase(repositoryFactory);
            if (id != parcoursDto.Id) return BadRequest();
            string role="";
            string email="";
            IUniversiteUser user=null;
            try
            {
                CheckSecu(out role, out email, out user);
            }
            catch (Exception e)
            {
                return Unauthorized();
            }
            
            if (!updateParcoursUc.IsAuthorized(role)) return Unauthorized();
            try
            {
                await updateParcoursUc.ExecuteAsync(parcoursDto.ToEntity());
                return NoContent();
            }
            catch (Exception e)
            {
                return ValidationProblem();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(long id)
        {
            var deleteParcoursUc = new DeleteParcoursUseCase(repositoryFactory);
            string role="";
            string email="";
            IUniversiteUser user=null;
            try
            {
                CheckSecu(out role, out email, out user);
            }
            catch (Exception e)
            {
                return Unauthorized();
            }
            
            if (!deleteParcoursUc.IsAuthorized(role)) return Unauthorized();
            try
            {
                await deleteParcoursUc.ExecuteAsync(id);
                return NoContent();
            }
            catch (Exception e)
            {
                return ValidationProblem();
            }
        }

        private void CheckSecu(out string role, out string email, out IUniversiteUser user)
        {
            role = "";
            ClaimsPrincipal claims = HttpContext.User;
            if (claims.FindFirst(ClaimTypes.Email) == null) throw new UnauthorizedAccessException();
            email = claims.FindFirst(ClaimTypes.Email).Value;
            if (email == null) throw new UnauthorizedAccessException();
            user = new FindUniversiteUserByEmailUseCase(repositoryFactory).ExecuteAsync(email).Result;
            if (user == null) throw new UnauthorizedAccessException();
            if (claims.Identity?.IsAuthenticated != true) throw new UnauthorizedAccessException();
            var ident = claims.Identities.FirstOrDefault();
            if (ident == null) throw new UnauthorizedAccessException();
            if (claims.FindFirst(ClaimTypes.Role) == null) throw new UnauthorizedAccessException();
            role = ident.FindFirst(ClaimTypes.Role).Value;
            if (role == null) throw new UnauthorizedAccessException();
        }
    }
}