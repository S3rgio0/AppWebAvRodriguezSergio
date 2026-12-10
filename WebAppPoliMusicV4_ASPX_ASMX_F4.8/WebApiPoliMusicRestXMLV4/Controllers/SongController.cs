using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    public class SongController : ApiController
    {
        private readonly SongRepository songRepository = new SongRepository();

        // GET api/song
        public IEnumerable<Song> Get()
        {
            return songRepository.GetSongs();
        }

        // GET api/song/5
        public IHttpActionResult Get(int id)
        {
            Song song = songRepository.GetSongById(id);
            if (song == null)
            {
                return NotFound();
            }
            return Ok(song);
        }

        // POST api/song
        public IHttpActionResult Post([FromBody] Song song)
        {
            if (song == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            song.Id = songRepository.AddSong(song);
            return CreatedAtRoute("DefaultApi", new { id = song.Id }, song);
        }

        // PUT api/song/5
        public IHttpActionResult Put(int id, [FromBody] Song song)
        {
            if (song == null || id != song.Id)
            {
                return BadRequest();
            }
            return songRepository.UpdateSong(song) > 0
                ? StatusCode(HttpStatusCode.NoContent)
                : (IHttpActionResult)NotFound();
        }

        // DELETE api/song/5
        public IHttpActionResult Delete(int id)
        {
            return songRepository.DeleteSong(id) > 0 ? (IHttpActionResult)Ok() : NotFound();
        }
    }
}
