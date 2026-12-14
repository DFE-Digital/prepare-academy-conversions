/// <reference types="cypress" />
import BasePage from './basePage';

class SignificantChangeSpecialistBaseConsiderations extends BasePage {
    public path = 'specialist-base-considerations';

    public verifyPageLoaded(): this {
        return this.verifyPageLoadedWithLegend(
            'Specialist base considerations',
            'Does the proposal meet the requirements set out for a specialist base in the operational guidance?'
        );
    }
}

const significantChangeSpecialistBaseConsiderations = new SignificantChangeSpecialistBaseConsiderations();

export default significantChangeSpecialistBaseConsiderations;
