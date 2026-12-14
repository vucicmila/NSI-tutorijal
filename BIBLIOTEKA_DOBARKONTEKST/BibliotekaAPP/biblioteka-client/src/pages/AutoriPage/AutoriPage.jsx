import { useEffect, useState } from "react";
import api from "../../api/api";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import AutoriSearchBar from "../../components/SearchBar/AutoriSearchBar";
import AutorList from "../../components/AutorList/AutorList";
import AddAutor from "../../components/AddAutor/AddAutor";
import "./AutoriPage.css";

function AutoriPage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [autori, setAutori] = useState([]);
  const [pretrazeno, setPretrazeno] = useState(false);
  const [showAddAutor, setShowAddAutor] = useState(false);

  const ucitajAutore = () => {
    api
      .get("/Autor/PreuzmiSveAutore")
      .then(res => {
        setAutori(res.data);
        setPretrazeno(true);
      })
      .catch(err => {
        console.error(err);
        setAutori([]);
        setPretrazeno(true);
      });
  };

  useEffect(() => {
    ucitajAutore();
  }, []);

  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
        SearchComponent={() => (
          <AutoriSearchBar
            setAutori={setAutori}
            setPretrazeno={setPretrazeno}
            onAdd={() => setShowAddAutor(true)}
          />
        )}
      />

      {ulogovaniBibliotekar && (
        <NavBar
          onRefreshAutori={ucitajAutore}

        />
      )}

      <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
        {pretrazeno && autori.length === 0 && (
          <p className="no-results">Nema rezultata za datu pretragu.</p>
        )}

        {autori.length > 0 && (
          <AutorList autori={autori} onRefresh={ucitajAutore} />
        )}

        {showAddAutor && (
          <AddAutor
            onClose={() => setShowAddAutor(false)}
            onSuccess={ucitajAutore}   
          />
        )}

      </main>

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>
  );
}

export default AutoriPage;
