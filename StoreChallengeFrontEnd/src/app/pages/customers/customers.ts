import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { map } from 'rxjs';

@Component({
  selector: 'app-customers',
  standalone: false,
  templateUrl: './customers.html',
  styleUrls: ['./customers.css']
})
export class Customers implements OnInit {

  baseApiUrl: string = environment.storeChallengeApiUrl;

  constructor(private httpClient: HttpClient) {

  }

  ngOnInit(): void {
    console.log('oi');
    this.httpClient.get(this.baseApiUrl + 'Order').pipe(
      map((response: any) => {
        console.log(response);
      })
    )
  }
}
