using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Validations;
using WebApplication2.Models;
using WebApplication2.Models.Dtos;

namespace WebApplication2.Controllers
{

    [Route("api/[controller]")]
    [ApiController]

    public class BloggerController : ControllerBase
    {

        [HttpGet]
        public ActionResult<Blogger> GetAllRecord()
        {

            using (var context = new BloggerDbContext())
            {
                var bloggers = context.Bloggers.ToList();

                if (bloggers != null)
                {
                    return Ok(new { message = "Sikeres lekérdezés!", result = bloggers });
                }

            }

            return BadRequest(new { message = "Sikertelen lekérdezés!" });

        }


        [HttpGet("ById")]
        public ActionResult<Blogger> GetRecordById(int id)
        {

            using (var context = new BloggerDbContext())
            {
                var blogger = context.Bloggers.FirstOrDefault(car => car.Id == id);

                if (blogger != null)
                {
                    return Ok(new { message = "Sikeres lekérdezés!", result = blogger });
                }

            }

            return NotFound(new { message = "Sikertelen lekérdezés!" });

        }


        [HttpPost]
        public ActionResult<Blogger> AddNewRecord(Blogger blogger)
        {

            using (var context = new BloggerDbContext())
            {
                var newBlogger = new Blogger
                {

                    Name = blogger.Name,
                    Email = blogger.Email,
                    RegTime = blogger.RegTime,
                    ModTime = blogger.ModTime

                };

                if (newBlogger != null)
                {
                    context.Bloggers.Add(newBlogger);
                    context.SaveChanges();
                    return StatusCode(201, newBlogger);
                }
                else
                {
                    return BadRequest(new { message = "Sikertelen hozzáadás!" });
                }
            }
        }


        [HttpDelete]
        public ActionResult DeleteRecord(int id)
        {

            using (var context = new BloggerDbContext())
            {
                var blogger = context.Bloggers.FirstOrDefault(blogger => blogger.Id == id);

                if (blogger != null)
                {
                    context.Bloggers.Remove(blogger);

                    context.SaveChanges();

                    return Ok(new { message = "Sikertelen törlés!" });
                }
                else
                {
                    return NotFound(new { message = "Nincs mit törölni!" });
                }
            }
        }


        [HttpPut]
        public ActionResult PutRecord(int id, UpdateBloggerDto updateCarDto)
        {

            using (var context = new BloggerDbContext())
            {
                var existingBlogger = context.Bloggers.FirstOrDefault(blogger => blogger.Id == id);

                if (existingBlogger != null)
                {
                    existingBlogger.Name = updateCarDto.Name;
                    existingBlogger.Email = updateCarDto.Email;
                    existingBlogger.RegTime = updateCarDto.RegTime;
                    existingBlogger.ModTime = updateCarDto.ModTime;

                    context.Bloggers.Update(existingBlogger);
                    context.SaveChanges();

                    return Ok(new { message = "Sikeres frisssítés!" });
                }

                return NotFound(new { message = "Nincs mit frissíteni!" });
            }

        }
    }
}
