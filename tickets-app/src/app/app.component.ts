

import { Component, OnInit } from '@angular/core';
import { TicketService } from './services/ticket.service';
import { Ticket } from './models/ticket';
import { CommonModule } from '@angular/common'; 
 

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  standalone: true, 
  imports: [CommonModule] 
})
export class AppComponent implements OnInit {
  title = 'Ticket Management Dashboard';
  tickets: Ticket[] = [];

  constructor(private ticketService: TicketService) { }

  ngOnInit(): void {
    this.ticketService.getTickets().subscribe({
      next: (data) => {
        this.tickets = data;
      },
      error: (error) => {
        console.error('Error fetching tickets:', error);
      }
    });
  }
}