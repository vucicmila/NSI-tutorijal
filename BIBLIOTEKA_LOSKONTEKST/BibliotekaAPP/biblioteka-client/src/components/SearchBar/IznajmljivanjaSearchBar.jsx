import React, { useState, useEffect } from "react";
import "./SearchBar.css";

function IznajmljivanjaSearchBar({
  searchBy, setSearchBy,
  query, setQuery,
  filter, setFilter,
  onAdd, onSearch,
  resetSignal
}) {

  useEffect(() => {
    setSearchBy("Broj članske karte");
    setQuery("");
    setFilter("Sva");
  }, [resetSignal]);

  useEffect(() => {
    //setQuery("");
  }, [searchBy]);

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
        <button data-testid="iznajmljivanje-add-btn" className="iznajmljivanja-add-btn" onClick={onAdd}>
          Dodaj iznajmljivanje
        </button>
      </div>

      <select
        data-testid="iznajmljivanje-bar-select-tip"
        className="iznajmljivanja-select"
        value={searchBy}
        onChange={e => setSearchBy(e.target.value)}
      >
        <option value="Broj članske karte">Broj članske karte</option>
        <option value="Inventarski broj">Inventarski broj</option>
      </select>

      <input
        data-testid="iznajmljivanje-bar-input"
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
        data-testid="iznajmljivanje-bar-select-filter"
        className="iznajmljivanja-select"
        value={filter}
        onChange={e => setFilter(e.target.value)}
      >
        <option value="Sva">Sva iznajmljivanja</option>
        <option value="Nevracena">Nevraćena iznajmljivanja</option>
        <option value="Prekoracena">Prekoračena iznajmljivanja</option>
      </select>

      <button data-testid="iznajmljivanje-search-btn" className="iznajmljivanja-search-btn" onClick={handleSearch}>
        Pretraži
      </button>
    </div>
  );
}


export default IznajmljivanjaSearchBar;
