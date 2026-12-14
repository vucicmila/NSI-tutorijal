import React from "react";
import { useEffect, useState } from "react";
import api from "../../api/api";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import ZanrList from "../../components/ZanrList/ZanrList";
import ZanroviSearchBar from "../../components/SearchBar/ZanroviSearchBar";
import AddZanr from "../../components/AddZanr/AddZanr";
import "./ZanroviPage.css";

function ZanroviPage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  
  const [zanrovi, setZanrovi] = useState([]);
  const [pretrazeno, setPretrazeno] = useState(false);
  const [showAddZanr, setShowAddZanr] = useState(false);


  const ucitajZanrove = () => {
    api
      .get("/Zanr/PreuzmiZanrove")
      .then(res => {
        setZanrovi(res.data);
        setPretrazeno(true);
      })
      .catch(err => {
        console.error(err);
        setZanrovi([]);
        setPretrazeno(true);
      });
  };

  useEffect(() => {
    ucitajZanrove();
  }, []);


  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
        SearchComponent={() => (
          <ZanroviSearchBar
            setZanrovi={setZanrovi}
            setPretrazeno={setPretrazeno}
            onAdd={() => setShowAddZanr(true)}
          />
        )}
      />

      {ulogovaniBibliotekar && 
        <NavBar 
          ulogovaniBibliotekar={ulogovaniBibliotekar}
          onRefreshZanrovi={ucitajZanrove}
        />
      }
      <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
        {pretrazeno && zanrovi.length === 0 && (
          <p className="no-results">Nema rezultata za datu pretragu.</p>
        )}

        {zanrovi.length > 0 && (
          <ZanrList
            zanrovi={zanrovi}
             onRefresh={ucitajZanrove}
          />
        )}
      </main>
      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />

      {showAddZanr && (
        <AddZanr
          onClose={() => setShowAddZanr(false)}
          onSuccess={ucitajZanrove}
        />
)}

    </>
  );
}

export default ZanroviPage;
