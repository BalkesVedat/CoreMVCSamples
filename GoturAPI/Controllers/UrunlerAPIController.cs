
using Gotur.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GoturAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UrunlerAPIController : ControllerBase
    {
        GoturContext DB = new GoturContext();

        [HttpGet("Mesaj")]
        public string Mesaj()
        {
            return "Merhaba Dünya!";
        }

        [HttpGet("Liste")]
        public IList<Urunler> UrunListesi()
        {
            return DB.Urunlers.ToList<Urunler>();
        }

        [HttpGet("UrunDetay/{id}")]
        public Urunler? UrunDetay(int id)
        {
            Urunler? urun = new Urunler();

            urun = DB.Urunlers.Where(x => x.UrunId.Equals(id)).FirstOrDefault();

            return urun;
        }

        [HttpPost("UrunEkle")]
        public async Task<string> UrunEkle(APIUrun urun)
        {
            try
            {
                Urunler u = new Urunler();

                u.UrunId = urun.UrunId;
                u.UrunAd = urun.UrunAd;
                u.Beden = urun.Beden;
                u.Renk = urun.Renk;
                u.Fiyat = urun.Fiyat;
                u.Foto = urun.Foto;
                u.KategoriId = urun.KategoriId;

                DB.Urunlers.Add(u);
                await DB.SaveChangesAsync();
                return "OK";
            }
            catch (Exception ex)
            {
                return "Hata - " + ex.Message;
            }

        }


        [HttpGet("Musteriler")]
        public IList<Musteriler> MusteriListesi()
        {
            return DB.Musterilers.ToList<Musteriler>();
        }

        [HttpGet("UrunSil/{id}")]
        public async Task<string> UrunSil(int id)
        {
            try
            {
                Urunler? urun = DB.Urunlers.Where(x=>x.UrunId.Equals(id)).FirstOrDefault();

                if (urun != null)
                { 
                    DB.Urunlers.Remove(urun);
                    await DB.SaveChangesAsync();
                }

                return "OK";
            }
            catch (Exception ex)
            {

                return "Hata - " + ex.Message;
            }   
        }

    }
}
