import { Component } from '@angular/core';
import { RouterOutlet,RouterLink, RouterModule } from '@angular/router';
import { Navbar } from './components/navbar/navbar';


@Component({
  selector: 'app-root',
  imports: [RouterOutlet,RouterModule, Navbar],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}
