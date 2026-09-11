import type { Product } from "../types/Product";

import sneakerImg from "../assets/sneaker.jpg";
import bagImg from "../assets/bag.jpg";
import cameraImg from "../assets/camera.jpg";
import cupImg from "../assets/cup.jpg";
import glassesImg from "../assets/glasses.jpg";
import iphoneImg from "../assets/iphone.jpg";

export const products: Product[] = [
  { id: 1, name: "Sneaker", brand: "Nike", price: 89.99, image: sneakerImg, inStock: true },
  { id: 2, name: "Bag", brand: "Coach", price: 700.00, image: bagImg, inStock: true },
  { id: 3, name: "Canon G7x mark III", brand: "Canon", price: 549.99, image: cameraImg, inStock: false },
  { id: 4, name: "Iced Coffee Cup", brand: "Starbucks", price: 14.99, image: cupImg, inStock: true },
  { id: 5, name: "Sunglasses", brand: "Ray-Ban", price: 129.99, image: glassesImg, inStock: true },
  { id: 6, name: "iPhone 18 pro", brand: "Apple", price: 2000.00, image: iphoneImg, inStock: false },
];