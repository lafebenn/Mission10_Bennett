export type Team = {
    teamId: number;
    teamName: string;
  };
  
  export type Bowler = {
    bowlerId: number;
    bowlerFirstName: string;
    bowlerMiddleInit?: string; // The ? means this might be null/empty
    bowlerLastName: string;
    team: Team;
    bowlerAddress: string;
    bowlerCity: string;
    bowlerState: string;
    bowlerZip: string;
    bowlerPhoneNumber: string;
  };