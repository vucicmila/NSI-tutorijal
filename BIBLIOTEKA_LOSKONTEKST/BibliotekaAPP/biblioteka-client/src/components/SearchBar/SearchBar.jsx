import { useEffect, useState } from "react";
import api from "../../api/api";
import "./SearchBar.css";

function SearchBar({ setKnjige, setPretrazeno, resetSignal}) {

  const [naslov, setNaslov] = useState("");
  const [autor, setAutor] = useState("");
  const [zanr, setZanr] = useState("");
  const [dostupno, setDostupno] = useState(false);
  const [listaZanrova, setListaZanrova] = useState([]);

  useEffect(() => {
    setNaslov("");
    setAutor("");
    setZanr("");
    setDostupno(false);
    setKnjige([]);
    setPretrazeno(false);
  }, [resetSignal]);


  useEffect(() => {
    api.get("/Zanr/PreuzmiZanrove")
        .then(res => {
          setListaZanrova(res.data);
        })
        .catch(err => {
          console.error("Greška pri učitavanju žanrova:", err);
        });
  }, []);

  const pretraziKnjige = () => {
    const dto = {
        Naziv: naslov,
        Zanr: zanr,
        Autor: autor,
        Dostupno: dostupno
    };

    api.post("/Knjiga/PretraziKnjige", dto)
    .then(res => {
      setKnjige(res.data);
      setPretrazeno(true);
    })
    .catch(err => {
      console.error(err);
      setKnjige([]);
      setPretrazeno(true);
    });
  };
  

  return (
    <header>
      

      <div className="search-bar">

        <input
            data-testid="search-naslov"
            type="text"
            placeholder="Naslov"
            value={naslov}
            onChange={e => setNaslov(e.target.value)}
            spellCheck = {false}
        />

        <input
            data-testid="search-autor"
            type="text"
            placeholder="Autor"
            value={autor}
            onChange={e => setAutor(e.target.value)}
            spellCheck = {false}
        />

        <select
            data-testid="search-zanr"
            value={zanr}
            onChange={e => setZanr(e.target.value)}
        >
            <option value="">Svi žanrovi</option>
            {listaZanrova.map(z => (
              <option key={z.id} value={z.naziv}>
                  {z.naziv}
              </option>
            ))}
        </select>

        <label>
            <input
              data-testid="search-dostupno"
              type="checkbox"
              checked={dostupno}
              onChange={e => setDostupno(e.target.checked)}
            />
          Dostupno
        </label>

      <button data-testid="search-button" onClick={pretraziKnjige}>Pretraži</button>

      </div>

    </header>
  );
}

export default SearchBar;
