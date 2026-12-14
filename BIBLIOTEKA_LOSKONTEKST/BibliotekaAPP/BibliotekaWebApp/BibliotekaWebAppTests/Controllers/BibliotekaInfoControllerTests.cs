using System;
using System.Threading.Tasks;
using BibliotekaWebApp.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using NUnit.Framework;
using DTO;
using Microsoft.AspNetCore.Http;

namespace BibliotekaWebAppTests.Controllers
{
    [TestFixture]
    public class BibliotekaInfoControllerTests
    {
        private BibliotekaContext _context = null!;
        private BibliotekaInfoController _controller = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<BibliotekaContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new BibliotekaContext(options);

            _context.BibliotekaInformacije.Add(new BibliotekaInfo
            {
                ID = 1,
                Naziv = "Test Biblioteka",
                Adresa = "Test Adresa 123",
                Telefon = "0123456789",
                Email = "test@biblioteka.rs",
                RadnoVreme = "08:00-20:00",
                Opis = "Opis test biblioteke",
                SlikaUrl = "/images/test.jpg"
            });

            _context.SaveChanges();

            _controller = new BibliotekaInfoController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        // ------------------- PreuzmiInfo -------------------

        [Test(Description = "PreuzmiInfo vraća informacije o biblioteci kada postoje")]
        public async Task PreuzmiInfo_PostojiInfo_VracaOk()
        {
            var result = await _controller.PreuzmiInfo();

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var ok = (OkObjectResult)result;
            var info = ok.Value as BibliotekaInfo;

            Assert.That(info, Is.Not.Null);
            Assert.That(info!.Naziv, Is.EqualTo("Test Biblioteka"));
        }

        [Test(Description = "PreuzmiInfo vraća NotFound kada info o biblioteci ne postoji")]
        public async Task PreuzmiInfo_NemaInfo_VracaNotFound()
        {
            _context.BibliotekaInformacije.RemoveRange(_context.BibliotekaInformacije);
            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiInfo();

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
            var notFound = (NotFoundObjectResult)result;
            Assert.That(notFound.Value as string, Is.EqualTo("Info o biblioteci nije pronađen"));
        }

        [Test(Description = "PreuzmiInfo vraća BadRequest kada se desi izuzetak")]
        public async Task PreuzmiInfo_Exception_VracaBadRequest()
        {
            var controller = new BibliotekaInfoController(null!);

            var result = await controller.PreuzmiInfo();

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var bad = (BadRequestObjectResult)result;
            Assert.That(bad.Value as string, Is.Not.Null.And.Not.Empty);
        }

        // ----------------- IzmeniFooterInfo -----------------

        [Test(Description = "IzmeniFooterInfo uspešno menja sve validne podatke")]
        public async Task IzmeniFooterInfo_ValidniPodaci_Uspesno()
        {
            var dto = new BibliotekaFooterDTO
            {
                Adresa = "Nova Adresa 456",
                Telefon = "0987654321",
                Email = "novi@email.rs",
                RadnoVreme = "09:00-18:00"
            };

            var result = await _controller.IzmeniFooterInfo(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var ok = (OkObjectResult)result;
            var info = ok.Value as BibliotekaInfo;

            Assert.That(info, Is.Not.Null);
            Assert.That(info!.Adresa, Is.EqualTo(dto.Adresa));
            Assert.That(info.Telefon, Is.EqualTo(dto.Telefon));
            Assert.That(info.Email, Is.EqualTo(dto.Email));
            Assert.That(info.RadnoVreme, Is.EqualTo(dto.RadnoVreme));
        }

        [Test(Description = "IzmeniFooterInfo vraća NotFound kada info o biblioteci ne postoji")]
        public async Task IzmeniFooterInfo_NemaInfo_VracaNotFound()
        {
            _context.BibliotekaInformacije.RemoveRange(_context.BibliotekaInformacije);
            await _context.SaveChangesAsync();

            var dto = new BibliotekaFooterDTO
            {
                Adresa = "Nova Adresa 456"
            };

            var result = await _controller.IzmeniFooterInfo(dto);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
            var notFound = (NotFoundObjectResult)result;
            Assert.That(notFound.Value as string, Is.EqualTo("Info o biblioteci nije pronađen"));
        }

        [Test(Description = "IzmeniFooterInfo vraća BadRequest kada se desi izuzetak")]
        public async Task IzmeniFooterInfo_Exception_VracaBadRequest()
        {
            var controller = new BibliotekaInfoController(null!);

            var dto = new BibliotekaFooterDTO
            {
                Adresa = "Nova Adresa 456"
            };

            var result = await controller.IzmeniFooterInfo(dto);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var bad = (BadRequestObjectResult)result;
            Assert.That(bad.Value as string, Is.Not.Null.And.Not.Empty);
        }

        // ----------------- IzmeniOsnovniInfo -----------------

        [Test(Description = "IzmeniOsnovniInfo uspešno menja naziv i opis biblioteke")]
        public async Task IzmeniOsnovniInfo_ValidniPodaci_Uspesno()
        {
            var dto = new BibliotekaOsnovniDTO
            {
                Naziv = "Nova Biblioteka",
                Opis = "Novi opis biblioteke"
            };

            var result = await _controller.IzmeniOsnovniInfo(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var ok = (OkObjectResult)result;
            var info = ok.Value as BibliotekaInfo;

            Assert.That(info, Is.Not.Null);
            Assert.That(info!.Naziv, Is.EqualTo(dto.Naziv));
            Assert.That(info.Opis, Is.EqualTo(dto.Opis));
        }

        [Test(Description = "IzmeniOsnovniInfo uspešno menja sliku i briše stare slike")]
        public async Task IzmeniOsnovniInfo_Slika_Uspesno()
        {
            var fileName = "test.jpg";
            var fileStream = new MemoryStream(new byte[] { 1, 2, 3 });
            var formFile = new FormFile(fileStream, 0, fileStream.Length, "Slika", fileName);

            var dto = new BibliotekaOsnovniDTO
            {
                Slika = formFile
            };

            var result = await _controller.IzmeniOsnovniInfo(dto);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var ok = (OkObjectResult)result;
            var info = ok.Value as BibliotekaInfo;

            Assert.That(info, Is.Not.Null);
            Assert.That(info!.SlikaUrl, Does.Contain("pocetna.jpg"));
        }

        [Test(Description = "IzmeniOsnovniInfo vraća NotFound kada info o biblioteci ne postoji")]
        public async Task IzmeniOsnovniInfo_NemaInfo_VracaNotFound()
        {
            _context.BibliotekaInformacije.RemoveRange(_context.BibliotekaInformacije);
            await _context.SaveChangesAsync();

            var dto = new BibliotekaOsnovniDTO
            {
                Naziv = "Nova Biblioteka"
            };

            var result = await _controller.IzmeniOsnovniInfo(dto);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
            var notFound = (NotFoundObjectResult)result;
            Assert.That(notFound.Value as string, Is.EqualTo("Info o biblioteci nije pronađen"));
        }
    }
}
