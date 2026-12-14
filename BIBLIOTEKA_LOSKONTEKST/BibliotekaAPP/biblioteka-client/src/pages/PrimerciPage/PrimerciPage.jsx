import React, { useEffect, useState } from "react";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import PrimerciSearchBar from "../../components/SearchBar/PrimerciSearchBar";
import PrimerakList from "../../components/PrimerakList/PrimerakList";
import AddPrimerak from "../../components/AddPrimerak/AddPrimerak";
import api from "../../api/api";
import "./PrimerciPage.css";

function PrimerciPage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [primerci, setPrimerci] = useState([]);
  const [filteredPrimerci, setFilteredPrimerci] = useState([]);
  const [error, setError] = useState("");
  const [pretrazeno, setPretrazeno] = useState(false); 
  const [showAddPrimerak, setShowAddPrimerak] = useState(false);


  
  const loadPrimerci = async () => {
    try {
      const res = await api.get("/Primerak/PreuzmiSvePrimerke");
      const data = Array.isArray(res.data) ? res.data : [];
      setPrimerci(data);
      setFilteredPrimerci(data);
      setPretrazeno(true);
      setError("");
    } catch (err) {
      console.error(err);
      setError("Greška pri učitavanju primeraka.");
      setPretrazeno(true);
    }
  };

  useEffect(() => {
    loadPrimerci();
  }, []);

  const refreshPrimerci = () => {
    loadPrimerci();
  };

  const handleSearch = async (searchBy, query) => {
    if (!query) {
      setFilteredPrimerci([]);
      setPretrazeno(true);
      return;
    }

    let data = [];

    try {
      if (searchBy === "Inventarski broj") {
        const res = await api.get(`/Primerak/PreuzmiPrimerak/${query}`);
        if (res.data && typeof res.data === "object") {
          data = [res.data];
        }
      } else if (searchBy === "ISBN") {
        try {
          const res = await api.get(`/Primerak/PreuzmiSvePrimerkeKnjige/${query}`);
          data = Array.isArray(res.data) ? res.data : [];
        } catch (err) {
          console.warn("ISBN pretraga nije vratila primerke:", err.response?.data || err.message);
          data = [];
        }
      }
    } catch (err) {
      console.error("Greška pri pretrazi inventarskog broja:", err.response?.data || err.message);
      data = [];
    }

    setFilteredPrimerci(data);
    setPretrazeno(true);
  };



  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
        SearchComponent={() => (
          <PrimerciSearchBar 
            onAdd={() => setShowAddPrimerak(true)} 
            onSearch={handleSearch} 
          />
        )}
      />

      {showAddPrimerak && (
        <AddPrimerak
          onClose={() => setShowAddPrimerak(false)}
          onSuccess={loadPrimerci}  
        />
      )}

      {ulogovaniBibliotekar && (
        <NavBar
          onRefreshPrimerci={refreshPrimerci}
        />
      )}


      <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
        {error && <p style={{ color: "red" }}>{error}</p>}

        {pretrazeno && filteredPrimerci.length === 0 ? (
          <p className="no-results">Nema rezultata za datu pretragu.</p>
        ) : (
          filteredPrimerci.length > 0 && (
            <PrimerakList primerci={filteredPrimerci} onRefresh={loadPrimerci} />
          )
        )}
      </main>

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>
  );
}

export default PrimerciPage;
