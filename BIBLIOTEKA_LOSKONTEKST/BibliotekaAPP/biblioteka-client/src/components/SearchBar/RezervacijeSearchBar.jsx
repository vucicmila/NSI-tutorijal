import React, { useEffect } from "react";
import "./SearchBar.css";

function RezervacijeSearchBar({
  searchBy, setSearchBy,
  query, setQuery,
  filter, setFilter,
  onAdd, onSearch,
  resetSignal
}) {
  useEffect(() => {
    setSearchBy("Broj članske karte");
    setQuery("");
    setFilter("Sve");
  }, [resetSignal, setSearchBy, setQuery, setFilter]);

  const handleSearch = () => {
    onSearch?.({
      searchBy,
      query: query.trim(),
      filter
    });
  };

  return (
    <div className="search-bar-iznajmljivanja">
      <div className="iznajmljivanja-buttons-container">
        <button data-testid="rezervacije-add-btn" className="iznajmljivanja-add-btn" onClick={onAdd}>
          Dodaj rezervaciju
        </button>
      </div>

      <select
        data-testid="rezervacije-search-select"
        className="iznajmljivanja-select"
        value={searchBy}
        onChange={e => setSearchBy(e.target.value)}
      >
        <option value="Broj članske karte">Broj članske karte</option>
        <option value="ISBN">ISBN</option>
      </select>

      <input
        data-testid="rezervacije-search-input"
        type="text"
        className="iznajmljivanja-input after-select"
        placeholder={`${searchBy}...`}
        value={query}
        onChange={e => {
          const value = e.target.value;
          if (searchBy === "Broj članske karte" && !/^\d*$/.test(value)) return;
          setQuery(value);
        }}
        onKeyDown={e => e.key === "Enter" && handleSearch()}
        spellCheck={false}
      />

      <select
        data-testid="rezervacije-search-filter"
        className="iznajmljivanja-select"
        value={filter}
        onChange={e => setFilter(e.target.value)}
      >
        <option value="Sve">Sve rezervacije</option>
        <option value="Aktivne">Aktivne rezervacije</option>
        <option value="Spremne">Spremne za preuzimanje</option>
        <option value="Zavrsene">Završene rezervacije</option>
      </select>

      <button data-testid="rezervacije-search-btn" className="iznajmljivanja-search-btn" onClick={handleSearch}>
        Pretraži
      </button>
    </div>
  );
}

export default RezervacijeSearchBar;
