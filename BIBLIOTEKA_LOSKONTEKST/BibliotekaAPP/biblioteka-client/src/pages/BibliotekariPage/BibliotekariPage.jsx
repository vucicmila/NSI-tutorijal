import { useEffect, useState } from "react";
import api from "../../api/api";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import BibliotekariSearchBar from "../../components/SearchBar/BibliotekariSearchBar";
import BibliotekarList from "../../components/BibliotekarList/BibliotekarList";
import AddBibliotekar from "../../components/AddBibliotekar/AddBibliotekar";

function BibliotekariPage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [bibliotekari, setBibliotekari] = useState([]);
  const [pretrazeno, setPretrazeno] = useState(false);
  const [showAddModal, setShowAddModal] = useState(false); 

  const ucitajBibliotekare = () => {
    api
      .get("/Bibliotekar/PreuzmiBibliotekare")
      .then(res => {
        setBibliotekari(res.data);
        setPretrazeno(true);
      })
      .catch(err => {
        console.error(err);
        setBibliotekari([]);
        setPretrazeno(true);
      });
  };

  useEffect(() => {
    ucitajBibliotekare(); 
  }, []);

  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
        SearchComponent={() => (
          <BibliotekariSearchBar
            setBibliotekari={setBibliotekari}
            setPretrazeno={setPretrazeno}
            onAdd={() => setShowAddModal(true)} 
          />
        )}
      />

      {ulogovaniBibliotekar && (
        <NavBar
          onRefreshBibliotekari={ucitajBibliotekare}
        />
      )}

      <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
        {pretrazeno && bibliotekari.length === 0 && (
          <p className="no-results">Nema rezultata za datu pretragu.</p>
        )}

        {bibliotekari.length > 0 && (
          <BibliotekarList
            bibliotekari={bibliotekari}
            ulogovaniBibliotekar={ulogovaniBibliotekar}
            onRefresh={ucitajBibliotekare}
          />
        )}
      </main>

      {showAddModal && (
        <AddBibliotekar
          onClose={() => setShowAddModal(false)} 
          onSuccess={ucitajBibliotekare} 
        />
      )}

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>
  );
}

export default BibliotekariPage;
