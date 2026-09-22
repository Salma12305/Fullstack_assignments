import { useState } from "react";
import type { movie } from "../Types/movie";
import initialMovies from "../Data/movies";

function useMovies() {
  const [movies, setMovies] = useState<movie[]>(initialMovies);

  function deleteMovie(id: number) {
    setMovies((prevMovies) => prevMovies.filter((m) => m.id !== id));
  }

  return { movies, deleteMovie };
}

export default useMovies;
