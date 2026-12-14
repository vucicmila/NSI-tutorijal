import { useEffect, useState } from "react";
import api from "../../api/api";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import KnjigeSearchBar from "../../components/SearchBar/KnjigeSearchBar";
import KnjigaList from "../../components/KnjigaList/KnjigaList";
import AddKnjiga from "../../components/AddKnjiga/AddKnjiga"; 
import "./KnjigePage.css";

function KnjigePage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [knjige, setKnjige] = useState([]);
  const [pretrazeno, setPretrazeno] = useState(false);
  const [showAddKnjiga, setShowAddKnjiga] = useState(false);

  const ucitajKnjige = () => {
    api
      .get("/Knjiga/PreuzmiSveKnjige")
      .then(res => {
        setKnjige(res.data);
        setPretrazeno(true);
      })
      .catch(err => {
        console.error("Greška pri učitavanju knjiga:", err);
        setKnjige([]);
        setPretrazeno(true);
      });
  };

  useEffect(() => {
    ucitajKnjige();
  }, []);

  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
        SearchComponent={() => (
          <KnjigeSearchBar
            setKnjige={setKnjige}
            setPretrazeno={setPretrazeno}
            onAdd={() => setShowAddKnjiga(true)}  
          />
        )}
      />

      {ulogovaniBibliotekar && (
        <NavBar onRefreshKnjige={ucitajKnjige} />
      )}

      <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
        {pretrazeno && knjige.length === 0 && (
          <p className="no-results">Nema rezultata za datu pretragu.</p>
        )}

        {knjige.length > 0 && (
          <KnjigaList knjige={knjige} onRefresh={ucitajKnjige} />
        )}

        {showAddKnjiga && (
          <AddKnjiga
            onClose={() => setShowAddKnjiga(false)}
            onSuccess={ucitajKnjige}
            data-testid="add-knjiga-modal"
          />
        )}
      </main>

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>
  );
}

export default KnjigePage;
