import type { movie } from "../Types/movie";

import inceptionPoster from "../assets/posters/inception.jpg";
import budapestPoster from "../assets/posters/budapest.jpg";
import darkknightPoster from "../assets/posters/darkknight.jpg";
import cocoPoster from "../assets/posters/coco.jpg";
import getoutPoster from "../assets/posters/getout.jpg";
import lalalandPoster from "../assets/posters/lalaland.jpg";

let initialMovies: movie[] = [
  {
    id: 1,
    title: "Inception",
    genre: "Sci-Fi",
    description:
      "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a CEO.",
    poster: inceptionPoster,
    releaseYear: 2010,
    rating: 8.8,
  },
  {
    id: 2,
    title: "The Grand Budapest Hotel",
    genre: "Comedy",
    description:
      "The adventures of a legendary concierge at a famous European hotel and the lobby boy who becomes his trusted friend.",
    poster: budapestPoster,
    releaseYear: 2014,
    rating: 8.1,
  },
  {
    id: 3,
    title: "The Dark Knight",
    genre: "Action",
    description:
      "When the menace known as the Joker wreaks havoc on Gotham, Batman must accept one of the greatest psychological tests of his ability to fight injustice.",
    poster: darkknightPoster,
    releaseYear: 2008,
    rating: 9.0,
  },
  {
    id: 4,
    title: "Coco",
    genre: "Animation",
    description:
      "Aspiring musician Miguel enters the Land of the Dead to uncover his family's mysterious history.",
    poster: cocoPoster,
    releaseYear: 2017,
    rating: 8.4,
  },
  {
    id: 5,
    title: "Get Out",
    genre: "Horror",
    description:
      "A young African-American visits his white girlfriend's parents for the weekend, where his uneasiness turns to horror.",
    poster: getoutPoster,
    releaseYear: 2017,
    rating: 7.7,
  },
  {
    id: 6,
    title: "La La Land",
    genre: "Romance",
    description:
      "While navigating their careers in Los Angeles, a pianist and an actress fall in love while attempting to reconcile their aspirations for the future.",
    poster: lalalandPoster,
    releaseYear: 2016,
    rating: 8.0,
  },
];

export default initialMovies;
