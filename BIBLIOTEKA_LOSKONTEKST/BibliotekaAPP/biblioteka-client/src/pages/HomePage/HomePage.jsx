import { useState } from "react";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import BaseInfo from "../../components/BaseInfo/BaseInfo";
import BookList from "../../components/BookList/BookList";
import NavBar from "../../components/NavBar/NavBar";
import SearchBar from "../../components/SearchBar/SearchBar";

import "./HomePage.css";

function HomePage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [knjige, setKnjige] = useState([]);
  const [pretrazeno, setPretrazeno] = useState(false);

  const [resetSearch, setResetSearch] = useState(0);

  const refreshHome = () => {
    setKnjige([]);
    setPretrazeno(false);
    setResetSearch(x => x + 1);   
  };

  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
        SearchComponent={SearchBar}
        searchProps={{
          setKnjige,
          setPretrazeno,
          resetSignal: resetSearch   
        }}
      />

      {ulogovaniBibliotekar && (
          <NavBar onRefreshHome={refreshHome} />
      )}

      <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
        {!pretrazeno && <BaseInfo ulogovaniBibliotekar={ulogovaniBibliotekar}/>}

        {pretrazeno && knjige.length === 0 && (
          <p className="no-results">Nema rezultata za datu pretragu.</p>
        )}

        {knjige.length > 0 && <BookList knjige={knjige} />}

        {pretrazeno && <BaseInfo ulogovaniBibliotekar={ulogovaniBibliotekar}/>}
      </main>

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>

  );
}


export default HomePage;
