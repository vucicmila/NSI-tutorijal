import React, { useState } from "react";
import "./SearchBar.css";

function PrimerciSearchBar({ onAdd, onSearch  }) {
  const [searchBy, setSearchBy] = useState("Inventarski broj");
  const [query, setQuery] = useState("");
  const [showAddPrimerak, setShowAddPrimerak] = useState(false);

  const pretraziPrimerke = () => {
    const q = query.trim();

    if (!q) {
      onSearch?.(searchBy, "");
      return;
    }

    onSearch?.(searchBy, q);
    setQuery("");
  };

  

  return (
    <div className="search-bar-knjige">
      <div className="buttons-container">
        <button data-testid="primerci-add-btn" className="zanr-add-btn" onClick={onAdd}>
          Dodaj primerak
        </button>
      </div>

      <select
        data-testid="primerci-search-select"
        className="search-bar-input"
        value={searchBy}
        onChange={e => setSearchBy(e.target.value)}
      >
        <option value="Inventarski broj">Inventarski broj</option>
        <option value="ISBN">ISBN</option>
      </select>

      <input
        data-testid="primerci-search-input"
        type="text"
        className="search-bar-input after-select"
        placeholder={`${searchBy}...`}
        value={query}
        onChange={e => setQuery(e.target.value)}
        spellCheck={false}
      />

      <button data-testid="primerci-search-btn" className="knjiga-btn" onClick={pretraziPrimerke}>
        Pretraži
      </button>
    </div>
  );
}

export default PrimerciSearchBar;
