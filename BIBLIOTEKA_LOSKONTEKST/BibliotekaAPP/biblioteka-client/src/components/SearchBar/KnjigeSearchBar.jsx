import React, { useState } from "react";
import api from "../../api/api";
import "./SearchBar.css";

function KnjigeSearchBar({ setKnjige, setPretrazeno, onAdd }) {
  const [searchBy, setSearchBy] = useState("Naslov"); 
  const [query, setQuery] = useState("");           
  const [primerci, setPrimerci] = useState(false);   

  const pretraziKnjige = () => {
    const q = query.trim();

    if (!q) {
      setKnjige([]);
      setPretrazeno(true);
      return;
    }

    if (searchBy === "Naslov") {
      const url = primerci
        ? `/Knjiga/PreuzmiKnjigePoNazivuSaPrimercima/${q}`
        : `/Knjiga/PreuzmiKnjigePoNazivu/${q}`;

      api.get(url)
        .then(res => {
          setKnjige(Array.isArray(res.data) ? res.data : []);
          setPretrazeno(true);
          setQuery("");
        })
        .catch(() => {
          setKnjige([]);
          setPretrazeno(true);
        });
    }

    if (searchBy === "ISBN") {
      const url = primerci
        ? `/Knjiga/PreuzmiKnjiguSaPrimercima/${q}`
        : `/Knjiga/PreuzmiKnjigu/${q}`;

      api.get(url)
        .then(res => {
          setKnjige(res.data ? [res.data] : []);
          setPretrazeno(true);
          setQuery("");
        })
        .catch(() => {
          setKnjige([]);
          setPretrazeno(true);
        });
    }
  };



  return (
    <div className="search-bar-knjige">
      <div className="buttons-container">
        <button data-testid="knjige-add-btn" className="zanr-add-btn" onClick={onAdd}>
          Dodaj knjigu
        </button>
      </div>

      <select
        data-testid="knjige-bar-select"
        className="search-bar-input"
        value={searchBy}
        onChange={e => setSearchBy(e.target.value)}
      >
        <option value="Naslov">Naslov</option>
        <option value="ISBN">ISBN</option>
      </select>

      <input
        data-testid="knjige-bar-input"
        type="text"
        className="search-bar-input after-select"
        placeholder={searchBy + "..."}
        value={query}
        onChange={e => setQuery(e.target.value)}
        spellCheck={false}
      />

      <label>
        <input
          data-testid="knjige-bar-checkbox"
          type="checkbox"
          checked={primerci}
          onChange={e => setPrimerci(e.target.checked)}
        />
        Primerci
      </label>

      <button data-testid="knjige-bar-btn" className="knjiga-btn" onClick={pretraziKnjige}>Pretraži</button>
    </div>
  );
}

export default KnjigeSearchBar;
