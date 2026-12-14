import { BrowserRouter, Routes, Route } from "react-router-dom";
import ProtectedRoute from "./helper/ProtectedRoute";
import { useEffect, useState } from "react";
import HomePage from "./pages/HomePage/HomePage";
import ZanroviPage from "./pages/ZanroviPage/ZanroviPage";
import BibliotekariPage from "./pages/BibliotekariPage/BibliotekariPage";
import AutoriPage from "./pages/AutoriPage/AutoriPage";
import ClanoviPage from "./pages/ClanoviPage/ClanoviPage";
import IznajmljivanjaPage from "./pages/IznajmljivanjaPage/IznajmljivanjaPage";
import KnjigePage from "./pages/KnjigePage/KnjigePage";
import PrimerciPage from "./pages/PrimerciPage/PrimerciPage";
import RezervacijePage from "./pages/RezervacijePage/RezervacijePage";

function App() {
  const [ulogovaniBibliotekar, setUlogovaniBibliotekar] = useState(null);

  useEffect(() => {
    const sacuvan = localStorage.getItem("bibliotekar");
    if (sacuvan) {
      setUlogovaniBibliotekar(JSON.parse(sacuvan));
    } 
  }, []); 

  return (
    <BrowserRouter>
      <Routes>
        <Route
          path="/"
          element={
            <HomePage
              ulogovaniBibliotekar={ulogovaniBibliotekar}
              setUlogovaniBibliotekar={setUlogovaniBibliotekar}
            />
          }
        />
        <Route
          path="/zanrovi"
          element={
            <ProtectedRoute ulogovaniBibliotekar={ulogovaniBibliotekar}>
            <ZanroviPage
              ulogovaniBibliotekar={ulogovaniBibliotekar}
              setUlogovaniBibliotekar={setUlogovaniBibliotekar}
            />
            </ProtectedRoute>
          }
        />
        <Route
          path="/bibliotekari"
          element={
            <ProtectedRoute ulogovaniBibliotekar={ulogovaniBibliotekar}>
            <BibliotekariPage
              ulogovaniBibliotekar={ulogovaniBibliotekar}
              setUlogovaniBibliotekar={setUlogovaniBibliotekar}
            />
            </ProtectedRoute>
          }
        />

        <Route
          path="/autori"
          element={
            <ProtectedRoute ulogovaniBibliotekar={ulogovaniBibliotekar}>
              <AutoriPage
                ulogovaniBibliotekar={ulogovaniBibliotekar}
                setUlogovaniBibliotekar={setUlogovaniBibliotekar}
              />
            </ProtectedRoute>
          }
        />
        <Route
          path="/clanovi"
          element={
            <ProtectedRoute ulogovaniBibliotekar={ulogovaniBibliotekar}>
            <ClanoviPage
              ulogovaniBibliotekar={ulogovaniBibliotekar}
              setUlogovaniBibliotekar={setUlogovaniBibliotekar}
            />
            </ProtectedRoute>
          }
        />
        <Route
          path="/iznajmljivanja"
          element={
            <ProtectedRoute ulogovaniBibliotekar={ulogovaniBibliotekar}>
            <IznajmljivanjaPage
              ulogovaniBibliotekar={ulogovaniBibliotekar}
              setUlogovaniBibliotekar={setUlogovaniBibliotekar}
            />
            </ProtectedRoute>
          }
        />
        <Route
          path="/knjige"
          element={
            <ProtectedRoute ulogovaniBibliotekar={ulogovaniBibliotekar}>
            <KnjigePage
              ulogovaniBibliotekar={ulogovaniBibliotekar}
              setUlogovaniBibliotekar={setUlogovaniBibliotekar}
            />
            </ProtectedRoute>
          }
        />
        <Route
          path="/primerci"
          element={
            <ProtectedRoute ulogovaniBibliotekar={ulogovaniBibliotekar}>
            <PrimerciPage
              ulogovaniBibliotekar={ulogovaniBibliotekar}
              setUlogovaniBibliotekar={setUlogovaniBibliotekar}
            />
            </ProtectedRoute>
          }
        />
        <Route
          path="/rezervacije"
          element={
            <ProtectedRoute ulogovaniBibliotekar={ulogovaniBibliotekar}>
            <RezervacijePage
              ulogovaniBibliotekar={ulogovaniBibliotekar}
              setUlogovaniBibliotekar={setUlogovaniBibliotekar}
            />
            </ProtectedRoute>
          }
        />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
