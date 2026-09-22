import { Link } from "react-router-dom";
import type { movie } from "../../Types/movie";
import "./style.css";

function MovieCard({
  movieData,
  onDelete,
}: {
  movieData: movie;
  onDelete: (id: number) => void;
}) {
  return (
    <div className="movie_card">
      <img
        src={movieData.poster}
        alt={movieData.title}
        className="movie_poster"
      />
      <h2>{movieData.title}</h2>
      <p>Genre: {movieData.genre}</p>
      <p>Year: {movieData.releaseYear}</p>
      <p>Rating: {movieData.rating}</p>
      <div style={{ display: "flex", gap: "10px", justifyContent: "center" }}>
        <Link to={`/movies/${movieData.id}`}>
          <button>View Details</button>
        </Link>
        <button onClick={() => onDelete(movieData.id)}>Delete</button>
      </div>
    </div>
  );
}

export default MovieCard;
