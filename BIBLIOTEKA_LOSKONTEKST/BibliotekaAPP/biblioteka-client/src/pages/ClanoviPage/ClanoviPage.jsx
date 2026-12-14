import { useEffect, useState } from "react";
import api from "../../api/api";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import ClanList from "../../components/ClanList/ClanList";
import ClanoviSearchBar from "../../components/SearchBar/ClanoviSearchBar";

function ClanoviPage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [clanovi, setClanovi] = useState([]);
  const [pretrazeno, setPretrazeno] = useState(false);

  const loadClanovi = async () => {
    const res = await api.get("/Clan/PreuzmiClanove");
    setClanovi(res.data);
  };

  useEffect(() => {
    loadClanovi();
  }, []);

  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
        SearchComponent={() => (
          <ClanoviSearchBar
            setClanovi={setClanovi}
            setPretrazeno={setPretrazeno}
            refreshClanovi={loadClanovi} 
          />

        )}
      />


      {ulogovaniBibliotekar && (
        <NavBar
          onRefreshClanovi={() => {
            loadClanovi();
            setPretrazeno(false); 
          }}
        />
      )}

      <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
        {pretrazeno && clanovi.length === 0 && (
          <p className="no-results">Nema rezultata za datu pretragu.</p>
        )}

        {clanovi.length > 0 && (
          <ClanList clanovi={clanovi} onRefresh={loadClanovi} />
        )}

      </main>

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>
  );
}

export default ClanoviPage;
