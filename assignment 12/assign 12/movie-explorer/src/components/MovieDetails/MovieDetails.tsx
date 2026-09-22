import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import type { movie } from "../../Types/movie";
import initialMovies from "../../Data/movies";

function MovieDetails() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const [movieItem, setMovieItem] = useState<movie | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    setLoading(true);
    setError("");

    try {
      const movieId = Number(id);
      const foundMovie = initialMovies.find((m) => m.id === movieId);

      if (!foundMovie) {
        setError("Movie not found.");
        setMovieItem(null);
      } else {
        setMovieItem(foundMovie);
      }
    } catch {
      setError("Something went wrong while loading this movie.");
    } finally {
      setLoading(false);
    }
  }, [id]);

  if (loading) {
    return <p style={{ textAlign: "center" }}>Loading...</p>;
  }

  if (error || !movieItem) {
    return (
      <div style={{ textAlign: "center" }}>
        <p>{error || "Movie not found."}</p>
        <button onClick={() => navigate("/")}>Back to Movies</button>
      </div>
    );
  }

  return (
    <div style={{ textAlign: "center" }}>
      <img
        src={movieItem.poster}
        alt={movieItem.title}
        style={{ width: "250px", borderRadius: "8px" }}
      />
      <h1>{movieItem.title}</h1>
      <p>Genre: {movieItem.genre}</p>
      <p>Release Year: {movieItem.releaseYear}</p>
      <p>Rating: {movieItem.rating}</p>
      <p style={{ maxWidth: "500px", margin: "10px auto" }}>
        {movieItem.description}
      </p>
      <button onClick={() => navigate("/")}>Back to Movies</button>
    </div>
  );
}

export default MovieDetails;
