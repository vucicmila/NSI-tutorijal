import React, { useEffect, useState } from "react";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import IznajmljivanjaSearchBar from "../../components/SearchBar/IznajmljivanjaSearchBar";
import IznajmljivanjeList from "../../components/IznajmljivanjeList/IznajmljivanjeList";
import ProveraClana from "../../components/ProveraClana/ProveraClana";
import AddIznajmljivanje from "../../components/AddIznajmljivanje/AddIznajmljivanje";
import api from "../../api/api";
import "./IznajmljivanjaPage.css";

function IznajmljivanjaPage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [iznajmljivanja, setIznajmljivanja] = useState([]);

  const [filteredIznajmljivanja, setFilteredIznajmljivanja] = useState([]);
  const [pretrazeno, setPretrazeno] = useState(false);
  const [error, setError] = useState("");

  const [searchBy, setSearchBy] = useState("Broj članske karte");
  const [query, setQuery] = useState("");
  const [filter, setFilter] = useState("Sva");

  const [resetSearch, setResetSearch] = useState(0);
  const [proveraClanaOpen, setProveraClanaOpen] = useState(false);
  const [showProveraClana, setShowProveraClana] = useState(false);
  const [showAddIznajmljivanje, setShowAddIznajmljivanje] = useState(false);


  const [brojClanskeZaDodavanje, setBrojClanskeZaDodavanje] = useState("");
  const [clanZaDodavanje, setClanZaDodavanje] = useState(null);


  const refreshIznajmljivanja = async () => {
    await ucitajIznajmljivanja();   
    setSearchBy("Broj članske karte");
    setQuery("");
    setFilter("Sva");
    setResetSearch(x => x + 1);     
  };

  const ucitajIznajmljivanja = async () => {
    try {
      const res = await api.get("/Iznajmljivanje/PreuzmiSvaIznajmljivanja");
      const data = Array.isArray(res.data) ? res.data : [];
      setIznajmljivanja(data);
      setFilteredIznajmljivanja(data);
      setPretrazeno(true);
      setError("");
    } catch (err) {
      console.error(err);
      setError("Greška pri učitavanju iznajmljivanja.");
      setPretrazeno(true);
    }
  };

  const handleSearch = async ({ searchBy, query, filter }) => {
    setError("");
    setPretrazeno(true);

    try {
      let res;

      if (!query) {
        if (filter === "Sva") {
          res = await api.get("/Iznajmljivanje/PreuzmiSvaIznajmljivanja");
        } else if (filter === "Nevracena") {
          res = await api.get("/Iznajmljivanje/PreuzmiSvaNevracenaIznajmljivanja");
        } else if (filter === "Prekoracena") {
          res = await api.get("/Iznajmljivanje/PreuzmiSvaPrekoracenaIznajmljivanja");
        }
      }

      else if (searchBy === "Broj članske karte") {
        if (filter === "Sva") {
          res = await api.get(
            `/Iznajmljivanje/PreuzmiIznajmljivanjaClana/${query}`
          );
        } else if (filter === "Nevracena") {
          res = await api.get(
            `/Iznajmljivanje/PreuzmiNevracenaIznajmljivanjaClana/${query}`
          );
        } else if (filter === "Prekoracena") {
          res = await api.get(
            `/Iznajmljivanje/PreuzmiPrekoracenaIznajmljivanjaClana/${query}`
          );
        }
      }

      else if (searchBy === "Inventarski broj") {
        if (filter === "Sva") {
          res = await api.get(
            `/Iznajmljivanje/PreuzmiIznajmljivanjaPrimerka/${query}`
          );
        } else if (filter === "Nevracena") {
          res = await api.get(
            `/Iznajmljivanje/PreuzmiNevracenaIznajmljivanjaPrimerka/${query}`
          );
        } else if (filter === "Prekoracena") {
          res = await api.get(
            `/Iznajmljivanje/PreuzmiPrekoracenaIznajmljivanjaPrimerka/${query}`
          );
        }
      }

      const data = Array.isArray(res?.data) ? res.data : [];
      setFilteredIznajmljivanja(data);

    } catch (err) {
      console.warn(err.response?.data || err.message);
      setFilteredIznajmljivanja([]);
    }
  };

  useEffect(() => {
    ucitajIznajmljivanja();
  }, []);

  return (
    <>
    <Header
      ulogovaniBibliotekar={ulogovaniBibliotekar}
      setUlogovaniBibliotekar={setUlogovaniBibliotekar}
      SearchComponent={IznajmljivanjaSearchBar}
      searchProps={{
        searchBy,
        setSearchBy,
        query,
        setQuery,
        filter,
        setFilter,
        onAdd: () => setShowProveraClana(true),
        onSearch: handleSearch,
        resetSignal: resetSearch
      }}
    />

      {ulogovaniBibliotekar && (
        <NavBar onRefreshHome={null} onRefreshIznajmljivanja={refreshIznajmljivanja} />
      )}

      {showProveraClana && (
        <ProveraClana
          onClose={() => setShowProveraClana(false)}
          onNoPrekoracenja={(brojClanske, clan) => {
            setBrojClanskeZaDodavanje(brojClanske);
            setClanZaDodavanje(clan);
            setShowAddIznajmljivanje(true);
          }}
        />
      )}

      {showAddIznajmljivanje && (
        <AddIznajmljivanje
          brojClanske={brojClanskeZaDodavanje}
          clan={clanZaDodavanje}
          onClose={() => setShowAddIznajmljivanje(false)}
          onSuccess={() => {
            setShowAddIznajmljivanje(false);
            refreshIznajmljivanja();
          }}
        />
      )}


        <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
          {error && <p style={{ color: "red" }}>{error}</p>}

          {pretrazeno && filteredIznajmljivanja.length === 0 ? (
            <p className="no-results">Nema rezultata za datu pretragu.</p>
          ) : (
            filteredIznajmljivanja.length > 0 && (
              <IznajmljivanjeList
                iznajmljivanja={filteredIznajmljivanja}
                onRefresh={ucitajIznajmljivanja}
              />
            )
          )}
        </main>

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>
  );
}

export default IznajmljivanjaPage;
